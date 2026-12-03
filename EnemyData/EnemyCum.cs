using System;
using System.Collections.Generic;
using System.Text;

namespace BPHBEnemyLoader.EnemyData
{
    public class EnemyCum
    {
        private int maxCum;
        private int cumReductionPerEjaculation;
        private int delayBetweenEjaculationsMs;
        private int damagePerEjaculation;
        private int lustGainPerEjaculation;

        internal EnemyCum(int maxCum, int cumReductionPerEjaculation, int delayBetweenEjaculationsMs, int damagePerEjaculation, int lustGainPerEjaculation)
        {
            this.maxCum = maxCum;
            this.cumReductionPerEjaculation = cumReductionPerEjaculation;
            this.damagePerEjaculation = damagePerEjaculation;
            this.delayBetweenEjaculationsMs = delayBetweenEjaculationsMs;
            this.lustGainPerEjaculation = lustGainPerEjaculation;
        }
    }
}
