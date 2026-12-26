using Application.Constants;
using Application.Contracts.Geographic;
using Application.Features.Captains.Dtos;
using StackExchange.Redis;
using System.Text.Json;

namespace Infrastructure.Services.Geographic
{
    internal sealed class CaptainLocationIndexService : ICaptainLocationIndexService
    {
        private readonly IDatabase _database;
        public CaptainLocationIndexService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        public async Task<bool> UpdateCaptainLocationAsync(Guid captainId, CaptainLocationDto location, CancellationToken cancellationToken)
        {
            var captainIdString = captainId.ToString();

            var indexKey = $"{CacheKeysConstants.CaptainH3IndexKey}:{captainIdString}";

            var cellKey = $"{CacheKeysConstants.CaptainH3CellKey}:{location.H3CellId}";

            var locationKey = $"{CacheKeysConstants.CaptainLocationDataKey}:{captainIdString}";

            var locationJson = JsonSerializer.Serialize(location);

            const string script = """
                local oldUpdatedAt =
                    redis.call('HGET', KEYS[1], 'updatedAt')

                local newUpdatedAt = tonumber(ARGV[3])

                if oldUpdatedAt and
                   newUpdatedAt <= tonumber(oldUpdatedAt) then
                    return 0
                end

                local oldCell =
                    redis.call('HGET', KEYS[1], 'cellId')

                if oldCell and oldCell ~= ARGV[2] then
                    redis.call('ZREM', ARGV[4] .. oldCell, ARGV[1])
                end

                redis.call('ZADD', KEYS[2], newUpdatedAt, ARGV[1])

                redis.call(
                    'HSET',
                    KEYS[1],
                    'cellId', ARGV[2],
                    'updatedAt', ARGV[3]
                )

                redis.call('EXPIRE', KEYS[1], 30)

                redis.call('SET', KEYS[3], ARGV[5], 'EX', 30)

                return 1
                """;

            var result = await _database.ScriptEvaluateAsync
            (
                script,
                [
                    indexKey,
                    cellKey,
                    locationKey
                ],
                [
                    captainIdString,
                    location.H3CellId,
                    location.UpdatedAt.ToUnixTimeMilliseconds(),
                    $"{CacheKeysConstants.CaptainH3CellKey}:",
                    locationJson
                ]
            );
            return (int)result == 1;
        }
        public async Task<CaptainLocationDto?> GetCaptainLocationAsync(Guid captainId, CancellationToken cancellationToken)
        {
            var captainIdString = captainId.ToString();
            var locationKey = $"{CacheKeysConstants.CaptainLocationDataKey}:{captainIdString}";

            var locationJson = await _database.StringGetAsync(locationKey);
            if (locationJson.IsNullOrEmpty)
                return null;

            return JsonSerializer.Deserialize<CaptainLocationDto>((string)locationJson!);
        }
        public async Task<IReadOnlyCollection<Guid>> GetCaptainIdsByCellsAsync(IReadOnlyCollection<string> cellIds, CancellationToken cancellationToken)
        {
            if (cellIds.Count == 0)
                return [];

            var cutoffTimestamp = DateTimeOffset.UtcNow.AddSeconds(-30).ToUnixTimeMilliseconds();
            var tasks = cellIds.Select(cellId =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                return GetActiveCaptainsByCellAsync(cellId, cutoffTimestamp);
            });

            var results = await Task.WhenAll(tasks);

            var captainIds = new HashSet<Guid>();

            foreach (var members in results)
            {
                foreach (var member in members)
                {
                    if (Guid.TryParse(member.ToString(), out var captainId))
                        captainIds.Add(captainId);
                }
            }

            return captainIds.ToArray();
        }
        public async Task<IReadOnlyCollection<CaptainLocationDto>> GetCaptainLocationsAsync(IReadOnlyCollection<Guid> captainIds, CancellationToken cancellationToken)
        {
            if (captainIds.Count == 0)
                return [];

            cancellationToken.ThrowIfCancellationRequested();

            var keys = captainIds
                .Select(captainId => (RedisKey)$"{CacheKeysConstants.CaptainLocationDataKey}:{captainId}")
                .ToArray();

            var locationsJson = await _database.StringGetAsync(keys);

            cancellationToken.ThrowIfCancellationRequested();

            var locations = new List<CaptainLocationDto>();

            foreach (var locationJson in locationsJson)
            {
                if (locationJson.IsNullOrEmpty)
                    continue;

                var location = JsonSerializer.Deserialize<CaptainLocationDto>(
                    (string)locationJson!);

                if (location is not null)
                    locations.Add(location);
            }

            return locations;
        }
        private async Task<RedisValue[]> GetActiveCaptainsByCellAsync(string cellId, long cutoffTimestamp)
        {
            var cellKey = $"{CacheKeysConstants.CaptainH3CellKey}:{cellId}";
            await _database.SortedSetRemoveRangeByScoreAsync(cellKey, double.NegativeInfinity, cutoffTimestamp);
            return await _database.SortedSetRangeByScoreAsync(cellKey, cutoffTimestamp, double.PositiveInfinity);
        }
    }
}