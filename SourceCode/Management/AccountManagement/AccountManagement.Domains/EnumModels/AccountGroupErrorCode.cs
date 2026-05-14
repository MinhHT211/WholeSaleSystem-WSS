namespace AccountManagement.Domains.EnumModels;

public enum eAccountGroupErrorCode
{
    [Description("The account group code is required.")]
    AccountGroupCodeRequired = 1,

    [Description("The account group name is required.")]
    AccountGroupNameRequired = 2,

    [Description("The account group was not found.")]
    AccountGroupNotFound = 3,

    [Description("The account group code duplicated.")]
    AccountGroupCodeDuplicated = 4,
}