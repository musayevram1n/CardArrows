namespace CardArrows.Core
{
    /// <summary>Seeded deterministic PRNG (mulberry32). Same seed gives the same numbers on every platform.</summary>
    public sealed class Prng
    {
        uint _state;

        public Prng(uint seed) { _state = seed; }

        public uint NextUInt()
        {
            unchecked
            {
                _state += 0x6D2B79F5u;
                uint z = _state;
                z = (z ^ (z >> 15)) * (z | 1u);
                z ^= z + (z ^ (z >> 7)) * (z | 61u);
                return z ^ (z >> 14);
            }
        }

        /// <summary>Random double in [0, 1).</summary>
        public double NextDouble() { return NextUInt() / 4294967296.0; }

        /// <summary>Random int in [min, max], both included.</summary>
        public int Next(int min, int max)
        {
            if (max <= min) return min;
            return min + (int)(NextUInt() % (uint)(max - min + 1));
        }

        /// <summary>Mixes a level number (and optional salt) into a well-spread seed.</summary>
        public static uint SeedFor(int level, int salt = 0)
        {
            unchecked
            {
                uint h = (uint)level * 0x9E3779B1u + (uint)salt * 0x85EBCA6Bu + 0x27D4EB2Fu;
                h ^= h >> 16; h *= 0x7FEB352Du;
                h ^= h >> 15; h *= 0x846CA68Bu;
                h ^= h >> 16;
                return h;
            }
        }
    }
}
