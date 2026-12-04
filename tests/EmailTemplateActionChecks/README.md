# Email-template action update checks

Local regression runner for `CRMOperation.UpdateEmailTemplateAsync` action-section selection and persistence serialization.

Contract for the existing template update endpoint:

- Omitted or null `action_section`: preserve existing actions for backward compatibility.
- `action_section: { "title": "", "actions": [] }`: replace the section with no actions.
- A nonempty actions array: replace the section using the existing formatting behavior.
- Explicit `actions: null`: reject as a bad request; callers must send an array.

Run from PlatformLibrary:

```powershell
dotnet run --project tests/EmailTemplateActionChecks/EmailTemplateActionChecks.csproj --no-restore
```

The checks use synthetic models, anonymous credentials and an overridden DynamoDB update method that captures requests in memory. No AWS calls, database writes, emails or provider operations execute. They verify serializer output, not deployed persistence or authorization enforcement.

Web2.0's removal of the temporary empty-action guard depends on this backend change. Release both changes together (or backend first) only after deployment is separately authorized. No deployment was performed as part of this work.
