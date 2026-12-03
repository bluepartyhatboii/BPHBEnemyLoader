using BPHBEnemyLoader.EnemyData;
using System;
using System.Collections.Generic;
using System.Text;

namespace BPHBEnemyLoader.Builders
{
    public class EnemyCumBuilder
    {
        private const int defaultValue = 9999999;
        private int maxCum = defaultValue;
        private int cumReductionPerEjaculation = defaultValue;
        private int delayBetweenEjaculationsMs = defaultValue;
        private int damagePerEjaculation = defaultValue;
        private int lustGainPerEjaculation = defaultValue;


        public EnemyCum Create()
        {
            if (defaultValue == maxCum)
            {
                throw new InvalidOperationException("maxCum is not set");
            }
            if (defaultValue == cumReductionPerEjaculation)
            {
                throw new InvalidOperationException("cumReductionPerEjaculation is not set");
            }
            if (defaultValue == delayBetweenEjaculationsMs)
            {
                throw new InvalidOperationException("delayBetweenEjaculationsMs is not set");
            }
            if (defaultValue == damagePerEjaculation)
            {
                throw new InvalidOperationException("damagePerEjaculation is not set");
            }
            if (defaultValue == lustGainPerEjaculation)
            {
                throw new InvalidOperationException("lustGainPerEjaculation is not set");
            }
            return new EnemyCum(maxCum, cumReductionPerEjaculation, delayBetweenEjaculationsMs, damagePerEjaculation, lustGainPerEjaculation);
        }

        public EnemyCumBuilder SetMaxCum(int maxCum)
        {
            if(maxCum < 0)
            {
                throw new ArgumentOutOfRangeException("maxCum");
            }
            this.maxCum = maxCum;
            return this;
        }

        public EnemyCumBuilder SetCumReductionPerEjaculation(int cumReductionPerEjaculation)
        {
            if (cumReductionPerEjaculation < 0) 
            {
                throw new ArgumentOutOfRangeException("cumReductionPerEjaculation");
            }
            this.cumReductionPerEjaculation = cumReductionPerEjaculation;
            return this;
        }

        public EnemyCumBuilder SetDelayBetweenEjaculationsMs(int delayBetweenEjaculationsMs)
        {
            if (delayBetweenEjaculationsMs < 0)
            {
                throw new ArgumentOutOfRangeException("delayBetweenEjaculationsMs");
            }
            this.delayBetweenEjaculationsMs = delayBetweenEjaculationsMs;
            return this;
        }

        public EnemyCumBuilder SetDamagePerEjaculation(int damagePerEjaculation)
        {
            if (damagePerEjaculation < 0)
            {
                throw new ArgumentOutOfRangeException("damagePerEjaculation");
            }
            this.damagePerEjaculation = damagePerEjaculation;
            return this;
        }

        public EnemyCumBuilder SetLustGainPerEjaculation(int lustGainPerEjaculation)
        {
            if (lustGainPerEjaculation < 0)
            {
                throw new ArgumentOutOfRangeException("lustGainPerEjaculation");
            }
            this.lustGainPerEjaculation = lustGainPerEjaculation;
            return this;
        }
    }
}
