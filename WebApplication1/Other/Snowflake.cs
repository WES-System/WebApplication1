using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snowflakebase
{
    class Snowflake
    {
        public long timestamp { get; set; } // 时间戳
        public long workerId { get; set; } // 工作机器ID
        public long datacenterId { get; set; } // 数据中心ID
        public long sequence { get; set; } // 序列号
    }
    class SnowflakeIdWorker
    {
        private const long twepoch = 1288834974657L;
        private const long workerIdBits = 5L;
        private const long datacenterIdBits = 5L;
        private const long maxWorkerId = -1L ^ (-1L << (int)workerIdBits);
        private const long maxDatacenterId = -1L ^ (-1L << (int)datacenterIdBits);
        private const long sequenceBits = 12L;
        private const long workerIdShift = sequenceBits;
        private const long datacenterIdShift = sequenceBits + workerIdBits;
        private const long timestampLeftShift = sequenceBits + workerIdBits + datacenterIdBits;
        private const long sequenceMask = -1L ^ (-1L << (int)sequenceBits);

        private static long lastTimestamp = -1L;
        private static readonly object syncLock = new object();
        private readonly long workerId;
        private readonly long datacenterId;
        private long sequence = 0L;

        public SnowflakeIdWorker(long workerId, long datacenterId, long sequence = 0L)
        {
            if (workerId > maxWorkerId || workerId < 0)
            {
                throw new ArgumentException($"worker Id can't be greater than {maxWorkerId} or less than 0");
            }
            if (datacenterId > maxDatacenterId || datacenterId < 0)
            {
                throw new ArgumentException($"datacenter Id can't be greater than {maxDatacenterId} or less than 0");
            }
            this.workerId = workerId;
            this.datacenterId = datacenterId;
            this.sequence = sequence;
        }

        public long NextId()
        {
            lock (syncLock)
            {
                long timestamp = GetTimestamp();
                if (timestamp < lastTimestamp)
                {
                    throw new Exception($"Invalid system clock, last timestamp was {lastTimestamp}");
                }
                if (lastTimestamp == timestamp)
                {
                    sequence = (sequence + 1) & sequenceMask;
                    if (sequence == 0)
                    {
                        timestamp = TilNextMillis(lastTimestamp);
                    }
                }
                else
                {
                    sequence = 0L;
                }
                lastTimestamp = timestamp;
                return ((timestamp - twepoch) << (int)timestampLeftShift) |
                    (datacenterId << (int)datacenterIdShift) |
                    (workerId << (int)workerIdShift) | sequence;
            }
        }

        private static long TilNextMillis(long lastTimestamp)
        {
            var timestamp = GetTimestamp();
            while (timestamp <= lastTimestamp)
            {
                timestamp = GetTimestamp();
            }
            return timestamp;
        }

        public static long GetTimestamp()
        {
            return DateTimeOffset.Now.ToUnixTimeMilliseconds();
        }
    }
}
