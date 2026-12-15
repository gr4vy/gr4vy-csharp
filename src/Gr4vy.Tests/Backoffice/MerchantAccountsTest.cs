using System.Threading.Tasks;
using Gr4vy;
using Gr4vy.Models.Components;
using Gr4vy.Models.Requests;
using Gr4vy.Tests.Utils;
using NUnit.Framework;

namespace Gr4vy.Tests.Backoffice
{
    /// <summary>
    /// Merchant account CRUD + partial update, plus the 3DS configuration
    /// sub-resource (reached at the request level — it requires real 3DS provider
    /// credentials the sandbox cannot validate).
    /// </summary>
    [TestFixture]
    [Parallelizable(ParallelScope.Self)]
    public class MerchantAccountsTest
    {
        private TestMerchant _m = null!;
        private Gr4vySDK Client => _m.Client;

        [OneTimeSetUp]
        public async Task OneTimeSetUp() => _m = await TestEnvironment.SetupMerchantAsync();

        [Test]
        public async Task Get_List_Update()
        {
            // The fixture's merchant account already exists (created in setup).
            var fetched = await Client.MerchantAccounts.GetAsync(_m.MerchantAccountId);
            Assert.That(fetched.Id, Is.EqualTo(_m.MerchantAccountId));

            var list = await Client.MerchantAccounts.ListAsync();
            Assert.That(list.Result, Is.Not.Null);

            // Partial update: change only the over-capture amount.
            var updated = await Client.MerchantAccounts.UpdateAsync(
                _m.MerchantAccountId,
                new MerchantAccountUpdate { OverCaptureAmount = 100 }
            );
            Assert.That(updated.Id, Is.EqualTo(_m.MerchantAccountId));
        }

        [Test]
        public async Task ThreeDsConfiguration_IsReached()
        {
            await Reach.ReachesAsync(
                () => Client.MerchantAccounts.ThreeDsConfiguration.ListAsync(_m.MerchantAccountId),
                "three-ds-configuration.list"
            );
        }

        /// <summary>
        /// Create sends an http:// website, which the API rejects before it
        /// contacts the card scheme, so the test never enrolls a merchant.
        /// </summary>
        [Test]
        public async Task NetworkTokenEnrollments_AreReached()
        {
            var enrollments = Client.MerchantAccounts.NetworkTokenEnrollments;

            var list = await enrollments.ListAsync(
                new ListNetworkTokenEnrollmentsRequest { MerchantAccountId = _m.MerchantAccountId }
            );
            Assert.That(list.Result, Is.Not.Null);

            await Reach.ReachesAsync(
                () =>
                    enrollments.CreateAsync(
                        _m.MerchantAccountId,
                        CreateNetworkTokenEnrollmentBody.CreateMastercard(
                            new MastercardNetworkTokenEnrollmentCreate
                            {
                                LegalName = "E2E Merchant Ltd",
                                DisplayName = "E2E Merchant",
                                WebsiteUrl = "http://example.com",
                            }
                        )
                    ),
                "network-token-enrollments.create"
            );
            await Reach.ReachesAsync(
                () => enrollments.GetAsync(_m.MerchantAccountId, "11111111-1111-1111-1111-111111111111"),
                "network-token-enrollments.get"
            );
        }
    }
}
