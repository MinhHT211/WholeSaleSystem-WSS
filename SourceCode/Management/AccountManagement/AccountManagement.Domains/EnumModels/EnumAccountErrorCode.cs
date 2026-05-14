namespace AccountManagement.Domains.EnumModels;

public enum eAccountErrorCode
{
    [Description("Username does not exist")]
    UserNameNotFound = 1,
    [Description("Incorrect password")]
    PasswordNotMatch = 2,
    [Description("You do not have permission to access the system")]
    SystemAccessDeny = 3,
    [Description("Account is currently inactive")]
    AccountInactive = 4,
    [Description("Account has been locked")]
    AccountLocked = 5,
    [Description("Invalid token")]
    AccessTokenInvalid = 6,
    [Description("Account not found")]
    AccountNotFound = 7,

    // Aliases for consistency with new code
    TokenInvalid = AccessTokenInvalid,
    AccountNotExist = AccountNotFound,
    PasswordIncorrect = PasswordNotMatch,
    TokenExpired = 19,

    [Description("The account username is required.")]
    AccountUsernameRequired = 8,

    [Description("The account password is required.")]
    AccountPasswordRequired = 9,

    [Description("The username duplicated.")]
    UsernameDuplicated = 10,

    [Description("Email is required.")]
    EmailRequired = 11,

    [Description("Email not found.")]
    EmailNotFound = 12,

    [Description("Verification code is required.")]
    VerificationCodeRequired = 13,

    [Description("Invalid or expired verification code.")]
    InvalidVerificationCode = 14,

    [Description("New password is required.")]
    NewPasswordRequired = 15,

    [Description("Failed to send verification email.")]
    FailedToSendEmail = 16,

    [Description("Current password is required.")]
    CurrentPasswordRequired = 17,

    [Description("Current password is incorrect.")]
    CurrentPasswordIncorrect = 18,

    [Description("The email already exists.")]
    EmailDuplicated = 19,
}