namespace OnOffboardingApi.Shared.Enums;

public enum CaseResourceStatus
{
    Pending = 1,
    InProgress = 2,
    /// <summary>Onboarding: access was provisioned for this resource.</summary>
    Granted = 3,
    /// <summary>Onboarding: step closed without granting access.</summary>
    CantBeGranted = 4,
    /// <summary>Offboarding: access was revoked for this resource.</summary>
    Revoked = 5,
    /// <summary>Offboarding: step closed; access could not be revoked (e.g. no active grant).</summary>
    CantBeRevoked = 6
}
