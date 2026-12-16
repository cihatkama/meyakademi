namespace MeyAkademi.BuildingBlocks.Security;

/// <summary>Oturum biletindeki iddia adları. Bileti Identity modülü üretir.</summary>
public static class SessionClaims
{
    public const string Session = "session";
    public const string FullSession = "full";
    public const string PasswordChangeRequired = "password-change-required";
    public const string MfaSetupRequired = "mfa-setup-required";
    public const string Permission = "permission";
    public const string StudentId = "student_id";
}
