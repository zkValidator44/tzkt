using NSwag.Annotations;
using Tzkt.Api.Services;

namespace Tzkt.Api
{
    public class StakerRewardsFilter : CycleRewardsFilter
    {
        /// <summary>
        /// Filter by staker.  
        /// Click on the parameter to expand more details.
        /// </summary>
        public AccountParameter? staker { get; set; }

        [OpenApiIgnore]
        public override bool Empty =>
            base.Empty && staker == null;

        public override string Normalize(string name) =>
            ResponseCacheService.BuildKey(base.Normalize(name), ("staker", staker));
    }
}
