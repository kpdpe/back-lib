# Referral earning window verification and rollout

Run `dotnet run --project tests/ReferralWindowChecks/ReferralWindowChecks.csproj`
from PlatformLibrary. These 37 executable checks exercise the production window
evaluator without AWS calls. They cover activation aliases, inclusive start,
exclusive expiry, elapsed 365-day duration across a leap year, missing activation,
late release/collection, hold periods, collection minimums, fixed bounds, disabled
windows, legacy zero duration, and invalid negative duration.

The three ReferralCommissionService creation methods and the legacy
RecordReferralAwardAmountAsync path call CanCreateCommissionAsync before writing
new commissions. ProcessReferralFeeAsync also checks before incrementing counters.
Existing commission retries retain the existing early return. No live DynamoDB
or Lambda end-to-end test was performed.

## Policy configuration

Keep ReferralProgramDb.StartDate/EndDate for program availability and set its
DefaultPayoutPolicyCode to the associated policy's PolicyCode. Set that policy to:

```json
{
  "PayoutWindowBasis": "referral_activation_date",
  "PayoutWindowDays": 365,
  "RequireWithinPayoutWindow": true
}
```

`referral_start_date` is also accepted. PayoutStartEpochMs/PayoutEndEpochMs remain
optional fixed bounds, applied to the earned date for rolling policies. Zero
duration retains legacy behavior. Rate and cycle-count limits remain independent.
For unlimited earning events during the year, configure the existing program
frequency appropriately; this change does not remove existing cycle caps.

New attribution records use ReferralActivatedDateEpochMs. Existing records without
that field use their original CreateDate, never the processing/payout date. Missing
or mismatched attribution cannot earn under an enforced rolling policy. If historic
CreateDate differs from actual activation, backfill the explicit timestamp before
enabling the policy. No live records or policy configuration were changed here.

## Files changed in the corrective pass

All paths below are relative to E:/GiveAnywhere/Platform/PlatformLibrary:

- DataModel/Table/ReferralPayoutPolicyDb.cs — document opt-in duration semantics.
- ReferralModel/ReferralCommissionService.cs — guard all three creation methods.
- ReferralModel/ReferralEligibilityDataProvider.cs — load matching activation only for enforced rolling policies.
- ReferralModel/ReferralOperation.cs — initialize activation in the other active creation path, guard legacy awards/counters, map policy duration.
- ReferralModel/ReferralPayoutEligibilityService.cs — shared window evaluator; compare earned date with activation plus duration; preserve aggregate collection eligibility.
- tests/ReferralWindowChecks/ReferralWindowChecks.csproj — executable verification project.
- tests/ReferralWindowChecks/Program.cs — regression checks.
- tests/ReferralWindowChecks/README.md — this report.

The earlier pass also changed DataModel/Table/ReferralAttributionDb.cs,
ReferralModel/ReferralAttributionService.cs, and ReferralModel/ReferralPolicyResolver.cs;
those changes were already present at the start of this corrective pass.
No source files under PlatformReferralAPI were changed in this pass.

## Build results

- ReferralModel.csproj: successful, zero warnings/errors.
- ReferralAPIService.sln: successful, including the shared service and all 21 Lambda
  projects. Initial full build had five existing CS8632 warnings in FileModel and
  AccountModel. Final incremental build after the last source change completed with
  zero warnings/errors.
- Regression checks: 37 passed.

## Deployment impact

Shared DataModel and ReferralModel are packaged into consuming Lambda artifacts;
they are not independently deployed services. Relevant referral workflow Lambdas:

- ReferralAPIProcessCommissionAvailability
- ReferralAPIProcessCommissionRelease
- ReferralAPICollectReferralCommission
- ReferralAPIManualRelease
- ReferralAPIProcessReferralPayout

Rebuilding/redeploying all 21 projects listed in ReferralAPIService.sln is a broader
consistent-library rollout option, but the read-only endpoints do not introduce
commission earning enforcement.

Commission creation was traced to PlatformPaymentAPI's
PaymentAPICompleteOneTimePay -> OneTimePay.CompleteOneTimePay. That service references
the separate physical copy at:
E:/GiveAnywhere/Platform/PlatformPaymentAPI/PaymentAPIService/PlatformProcessorLibrary/PlatformLibrary.
It does not contain CanCreateCommissionAsync. The updated library must be integrated
there and PaymentAPICompleteOneTimePay rebuilt and deployed to enforce the window
in the live payment producer. That separate checkout was inspected, not modified
or built in this task. A referral-only deployment is therefore insufficient.

New organization activation was traced to OrganizationAPIProcessCreateOrganization
-> Organization.CompleteCreateAccountAsync -> ReferralAttributionService.Create.
Rebuild/deploy that consumer with the updated shared library to persist explicit
activation on new organizations. Its service references the main PlatformLibrary.

No AWS deployment was performed. The previously identified malformed Referral API
deployment batch script is outside this corrective pass and still needs repair
before using that script for rollout.
