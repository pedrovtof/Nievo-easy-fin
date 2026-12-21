using System.ComponentModel;

namespace NievoEasyFin.Application.Interfaces.Enum;

/// <summary>
/// Enum for API erros.
/// The message by default is ENGLISH-EUA.
/// ENDPOINT + SERVICE + STATUS_CODE + ERROR_MESSAGE
/// </summary>
public enum EnumErrosApi
{
    #region CreateUserAsync

    /// <summary>
    /// Name must not be empty
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_NAME_EMPTY_NULL,

    /// <summary>
    /// The name must be between 2 and 100 letters
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_NAME_WITH_WRONG_LENGHT,

    /// <summary>
    /// Password must not be empty
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_PASSWORD_EMPTY_NULL,

    /// <summary>
    /// The password must be between 6 and 12 letters
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_PASSWORD_WITH_WRONG_LENGHT,

    /// <summary>
    /// Password must have at least one uppercase letter, one lowercase letter, one number and one special character
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_PASSWORD_WRONG_FORMAT,

    /// <summary>
    /// Email must not be empty
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_EMAIL_EMPTY_NULL,

    /// <summary>
    /// Email already exists
    /// </summary>
    [Description("User already exists or email is invalid")]
    POSTCREATEUSERASYNC_AUTHSERVICE_400_EMAIL_ALREADY_EXISTS,

    /// <summary>
    /// Email has invalid value
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_EMAIL_INVALID,

    /// <summary>
    /// The user most provider the host
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_HOST_NULL_OR_EMPTY,

    /// <summary>
    /// The user most provider the AGENT
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_USER_AGENT_NULL_OR_EMPTY,

    /// <summary>
    /// The user most accept the terms
    /// </summary>
    POSTCREATEUSERASYNC_AUTHSERVICE_400_TERMS_NOT_ACCEPTED,

    /// <summary>
    /// Unfortunately an error happened during the process confirming the terms, please try again later
    /// </summary>
    [Description("Unfortunately an error happened during the process confirming the terms, please try again later")]
    POSTCREATEUSERASYNC_AUTHSERVICE_400_ERROR_WHILE_ACCEPT_TERMS,

    /// <summary>
    /// User not exists, user is blocked or email is not validated
    /// </summary>
    [Description("User not exists, user is blocked or email is not validated")]
    POSTCREATEUSERASYNC_AUTHSERVICE_400_EMAIL_NOT_VALIDATED,

    /// <summary>
    /// User created with sucess"
    /// </summary>
    [Description("User created with sucess")]
    POSTCREATEUSERASYNC_AUTHSERVICE_201_CREATED,

    #endregion CreateUserAsync

    #region CreateUserSsoAsync

    /// <summary>
    /// Provider name is null or empty
    /// </summary>
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NULL_OR_EMPTY,

    /// <summary>
    /// Provider do not exists
    /// </summary>
    [Description("This provider is unknown")]
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NOT_CONFIGURED,

    /// <summary>
    /// Provider inactive
    /// </summary>
    [Description("This provider may be inactive")]
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_INACTIVE,

    /// <summary>
    /// Provider do not exists
    /// </summary>
    [Description("Invalid provider response")]
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NOT_200_RESPONSE,

    /// <summary>
    /// Provider name is null or empty
    /// </summary>
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_ACCESS_TOKEN_ID_NULL_OR_EMPTY,

    /// <summary>
    /// The user most provider the host
    /// </summary>
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_HOST_NULL_OR_EMPTY,

    /// <summary>
    /// The user most provider the AGENT
    /// </summary>
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_USER_AGENT_NULL_OR_EMPTY,

    /// <summary>
    /// The user most accept the terms
    /// </summary>
    [Description("The user most accept the terms")]
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_TERMS_NOT_ACCEPTED,

    /// <summary>
    /// Unfortunately an error happened during the process confirming the terms, please try again later
    /// </summary>
    [Description("Unfortunately an error happened during the process confirming the terms, please try again later")]
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_ERROR_WHILE_ACCEPT_TERMS,

    /// <summary>
    /// Provider id is not valid
    /// </summary>
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_ACCESS_TOKEN_ID_INVALID,

    /// <summary>
    /// User already exist
    /// </summary>
    [Description("User alerady exists")]
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_200_USER_ALREADY_EXISTS,

    /// <summary>
    /// User already exist
    /// </summary>
    [Description("User created with sucess")]
    POSTCREATEUSERSSOASYNC_AUTHSERVICE_201_CREATED,

    #endregion CreateUserSsoAsync

    #region LoginUserRequest

    /// <summary>
    /// Email is empty or null
    /// </summary>
    POSTLOGINUSERASYNC_AUTHSERVICE_400_EMAIL_EMPTY_NULL,

    /// <summary>
    /// Password is empty or null
    /// </summary>
    POSTLOGINUSERASYNC_AUTHSERVICE_400_PASSWORD_EMPTY_NULL,

    /// <summary>
    /// The user may not have an account or the password is incorrect
    /// </summary>
    [Description("The user may not have an account or the password is incorrect")]
    POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// The user may be blocked or invalidated
    /// </summary>
    [Description("The user may be blocked or invalidated")]
    POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_BLOCKED,

    /// <summary>
    /// User with wrong password,
    /// </summary>
    [Description("The user may not have an account or the password is incorrect")]
    POSTLOGINUSERASYNC_AUTHSERVICE_400_WRONG_PASSWORD,

    /// <summary>
    /// Provider Sso do not exists
    /// </summary>
    [Description("The user may not have an account or the password is incorrect")]
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDERSSO_NOT_CONFIGURED,

    /// <summary>
    /// The user may not have an account
    /// </summary>
    [Description("The user may not have an account")]
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_USER_BLOCKED,

    /// <summary>
    /// The user may is blocked or the password is incorrect
    /// </summary>
    [Description("The user may is blocked or the password is incorrect")]
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Provider do not exists
    /// </summary>
    [Description("This provider is unknown")]
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NOT_CONFIGURED,

    /// <summary>
    /// Provider inactive
    /// </summary>
    [Description("This provider may be inactive")]
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_INACTIVE,

    /// <summary>
    /// Provider do not exists
    /// </summary>
    [Description("Invalid provider response")]
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NOT_200_RESPONSE,

    /// <summary>
    /// Provider name is null or empty
    /// </summary>
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NULL_OR_EMPTY,

    /// <summary>
    /// Provider name is null or empty
    /// </summary>
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_ACCESS_TOKEN_ID_NULL_OR_EMPTY,

    #endregion LoginUserRequest

    #region ResetPasswordRequest

    /// <summary>
    /// Invalid email
    /// </summary>
    POSTRESETPASSWORDASYNC_AUTHSERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Empty or null email
    /// </summary>
    POSTRESETPASSWORDASYNC_AUTHSERVICE_400_EMAIL_NULL_OR_EMPTY,

    /// <summary>
    /// The user may not have an account or may need to wait a bit longer for another token.
    /// </summary>
    [Description("The user may not have an account or may need to wait a bit longer for another token.")]
    POSTRESETPASSWORDASYNC_AUTHSERVICE_404_USER_NOT_FOUNND,

    [Description("The user may not have an account or may need to wait a bit longer for another token.")]
    POSTRESETPASSWORDASYNC_AUTHSERVICE_400_USER_TOKEN_FOUND_IN_CACHE,

    [Description("Token created.")]
    POSTRESETPASSWORDASYNC_AUTHSERVICE_201_USER_TOKEN,

    /// <summary>
    /// Invalid email
    /// </summary>
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Empty or null email
    /// </summary>
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_EMAIL_NULL_OR_EMPTY,

    /// <summary>
    /// Email not found, validate if you typed it correctly
    /// </summary>
    [Description("Email not found, validate if you typed it correctly")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Invalid Token format, must be bigger than 0
    /// </summary>
    [Description("Invalid Token format, must be bigger than 0")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_INVALID_TOKEN_FORMAT,

    /// <summary>
    /// The user may not have an account or may need to request another token.
    /// </summary>
    [Description("The user may not have an account or may need to request another token.")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_404_USER_TOKEN_NOT_FOUND_IN_CACHE,

    /// <summary>
    /// 
    /// </summary>
    [Description("The token is not valid")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_TOKEN_INVALID,

    /// <summary>
    /// Password reset with sucess
    /// </summary>
    [Description("The token is not valid")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_200_PASSWORD_RESET,

    /// <summary>
    /// Password must not be empty
    /// </summary>
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_PASSWORD_EMPTY_NULL,

    /// <summary>
    /// The password must be between 6 and 12 letters
    /// </summary>
    [Description("The token is not valid")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_PASSWORD_WITH_WRONG_LENGHT,

    /// <summary>
    /// Password must have at least one uppercase letter, one lowercase letter, one number and one special character
    /// </summary>
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_PASSWORD_WRONG_FORMAT,

    /// <summary>
    /// The new password must not be the same as the current one.
    /// </summary>
    [Description("The new password must not be the same as the current one")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_PASSWORD_IS_THE_SAME,

    /// <summary>
    /// A error was ocurred, please try again latter.
    /// </summary>
    [Description("An error has happened during the operation. Please try again later.")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_PASSWORD_NOT_UPDATED,

    /// <summary>
    /// Password changed.
    /// </summary>
    [Description("Password changed.")]
    PATCHRESETPASSWORDASYNC_AUTHSERVICE_200_PASSWORD_CHANGED,

    #endregion ResetPasswordRequest

    #region ValidateEmailRequest

    POSTVALIDATEEMAILASYNC_AUTHSERVICE_400_EMPTY_EMAIL,

    POSTVALIDATEEMAILASYNC_AUTHSERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Token is not valid
    /// </summary>
    [Description("The token is not valid")]
    POSTVALIDATEEMAILASYNC_AUTHSERVICE_400_INVALID_TOKEN,

    /// <summary>
    /// The user may not have an account, email is incorrect or The user may have already been validated
    /// </summary>
    [Description("The user may not have an account, email is incorrect or The user may have already been validated")]
    POSTVALIDATEEMAILASYNC_AUTHSERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// The user may have already been validated
    /// </summary>
    [Description("The user may not have an account, email is incorrect or The user may have already been validated")]
    POSTVALIDATEEMAILASYNC_AUTHSERVICE_404_USER_BLOCKED_OR_VALIDATED,

    /// <summary>
    /// Was not possible to found one token for this email
    /// </summary>
    [Description("Was not possible to found one token for this email")]
    POSTVALIDATEEMAILASYNC_AUTHSERVICE_404_TOKEN_NOTFOUND_IN_CACHE,

    /// <summary>
    /// Token does not match, please try again
    /// </summary>
    [Description("Token does not match, please try again")]
    POSTVALIDATEEMAILASYNC_AUTHSERVICE_404_WRONG_TOKEN,

    /// <summary>
    /// Email validated.
    /// </summary>
    [Description("Email validated")]
    POSTVALIDATEEMAILASYNC_AUTHSERVICE_200_USER_VALIDATED,

    /// <summary>
    /// There has an error during the process, pleasy try again latter
    /// </summary>
    [Description("There has an error during the process, pleasy try again latter")]
    POSTVALIDATEEMAILASYNC_AUTHSERVICE_200_ERROR_VALIDATE_EMAIL,

    #endregion ValidateEmailRequest

    #region SendValidateEmailRequest

    POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_400_EMPTY_EMAIL,

    POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// "The user may have already been validated, not have an account or email is incorrect"
    /// </summary>
    [Description("The user may have already been validated, not have an account or email is incorrect")]
    POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// "The user may have already been validated, not have an account or email is incorrect"
    /// </summary>
    [Description("The user may have already been validated, not have an account or email is incorrect")]
    POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_404_USER_BLOCKED_OR_VALIDATED,

    /// <summary>
    /// Token already exists, please wait and try again later
    /// </summary>
    [Description("Token already exists, please wait and try again later")]
    POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_400_TOKEN_FOUND_IN_CACHE,

    /// <summary>
    /// Token created.
    /// </summary>
    [Description("Token created.")]
    POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_200_TOKEN_CREATED,

    #endregion SendValidateEmailRequest

    #region GetAcceptTerms

    /// <summary>
    /// Terms not found
    /// </summary>
    [Description("Terms not found")]
    GETACCEPTTERMSASYNC_AUTHSERVICE_400_TERMS_NOT_FOUND,

    #endregion GetAcceptTerms

    #region PostAccountsBanks

    /// <summary>
    /// Empty name.
    /// </summary>
    POSTACCOUNTSBANKS_CORESERVICE_400_EMPTY_NAME,

    /// <summary>
    /// Empty bankType.
    /// </summary>
    POSTACCOUNTSBANKS_CORESERVICE_400_EMPTY_BANKTYPE,

    /// <summary>
    /// Bank type less than 0.
    /// </summary>
    POSTACCOUNTSBANKS_CORESERVICE_400_LESS_THAN_0_BANKTYPE,

    /// <summary>
    /// There is already a bank with this configuration
    /// </summary>
    [Description("There is already a bank with this configuration")]
    POSTACCOUNTSBANKS_CORESERVICE_400_BANK_ALREADY_EXISTS,

    /// <summary>
    /// Unfortunately, the specified type is invalid
    /// </summary>
    [Description("Unfortunately, the specified type is invalid")]
    POSTACCOUNTSBANKS_CORESERVICE_400_BANKTYPE_INVALID,

    /// <summary>
    /// Created with sucess
    /// </summary>
    [Description("Created with sucess")]
    POSTACCOUNTSBANKS_CORESERVICE_200_CREATED,

    #endregion

    #region PostAccountsUserBanks

    /// <summary>
    /// Invalid bank id
    /// </summary>
    POSTUSERBANKSASYNC_CORESERVICE_400_INVALID_BANKTYPE,

    /// <summary>
    /// Empty Bank name
    /// </summary>
    POSTUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME,

    /// <summary>
    /// Null or empty email
    /// </summary>
    POSTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email
    /// </summary>
    POSTUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// It was not possible to find any user to link to the bank.
    /// </summary>
    [Description("It was not possible to find any user to link to the bank.")]
    POSTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Not found any bank with this identification.
    /// </summary>
    [Description("Not found any bank with this identification.")]
    POSTUSERBANKSASYNC_CORESERVICE_400_BANK_NOT_FOUND,

    /// <summary>
    /// Already exists one user in this bank.
    /// </summary>
    [Description("Already exists one user in this bank.")]
    POSTUSERBANKSASYNC_CORESERVICE_400_ALREADY_EXISTS_USER_BANK,

    /// <summary>
    /// Created with sucess
    /// </summary>
    [Description("Created with sucess")]
    POSTUSERBANKSASYNC_CORESERVICE_200_CREATED,

    #endregion

    #region GetBanksRequest

    /// <summary>
    /// Invalid page.
    /// </summary>
    GETBANKSASYNC_AUTHSERVICE_400_INVALID_PAGE,

    /// <summary>
    /// Invalid page size.
    /// </summary>
    GETBANKSASYNC_AUTHSERVICE_400_INVALID_PAGE_SIZE,

    #endregion

    #region GetUserBanksRequest

    /// <summary>
    /// Empty email.
    /// </summary>
    GETUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    GETUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// It was not possible to find a user with your configuration.
    /// </summary>
    [Description("It was not possible to find a user with your configuration.")]
    GETUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND,

    #endregion

    #region PostBankCardRequest

    /// <summary>
    /// Empty name.
    /// </summary>
    POSTBANKCARDASYNC_CORESERVICE_400_EMPTY_NAME,

    /// <summary>
    /// The name must be between 2 and 100 letters.
    /// </summary>
    [Description("The name must be between 2 and 100 letters")]
    POSTBANKCARDASYNC_CORESERVICE_400_INVALID_NAME,

    /// <summary>
    /// Invalid flag
    /// </summary>
    POSTBANKCARDASYNC_CORESERVICE_400_INVALID_FLAG,

    /// <summary>
    /// Empty bank id.
    /// </summary>
    POSTBANKCARDASYNC_CORESERVICE_400_EMPTY_BANK_ID,

    /// <summary>
    /// Invalid bank id.
    /// </summary>
    POSTBANKCARDASYNC_CORESERVICE_400_INVALID_BANK_ID,

    /// <summary>
    /// There isn't any bank with that id, try again with another one.
    /// </summary>
    [Description("There isn't any bank with that id, try again with another one.")]
    POSTBANKCARDASYNC_CORESERVICE_404_BANK_NOT_FOUND,

    /// <summary>
    /// There isn't any bank with that id, try again with another one.
    /// </summary>
    [Description("There isn't any flag with that name, try again with another one.")]
    POSTBANKCARDASYNC_CORESERVICE_404_FLAG_NOT_FOUND,

    /// <summary>
    /// Empty card type.
    /// </summary>
    POSTBANKCARDASYNC_CORESERVICE_400_EMPTY_CARD_TYPE,

    /// <summary>
    /// Invalid card type.
    /// </summary>
    POSTBANKCARDASYNC_CORESERVICE_400_INVALID_CARD_TYPE,

    /// <summary>
    /// There isn't any Card type with that id, try again with another one.
    /// </summary>
    [Description("There isn't any card type with that id, try again with another one.")]
    POSTBANKCARDASYNC_CORESERVICE_404_CARD_TYPE_NOT_FOUND,

    /// <summary>
    /// The card already exists, you may want to validate if it is active.
    /// </summary>
    [Description("The card already exists, you may want to validate if it is active.")]
    POSTBANKCARDASYNC_CORESERVICE_400_CARD_ALREADY_EXISTS,

    /// <summary>
    /// Card created with sucess.
    /// </summary>
    [Description("Card created with sucess.")]
    POSTBANKCARDASYNC_CORESERVICE_200_CARD_CREATED,

    #endregion

    #region GetCardTypeRequest

    /// <summary>
    /// Invalid page
    /// </summary>
    GETCARDTYPEASYNC_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// Invalid pageSize
    /// </summary>
    GETCARDTYPEASYNC_CORESERVICE_400_INVALID_PAGE_SIZE,

    #endregion

    #region GetBankCardFlag

    /// <summary>
    /// Invalid page
    /// </summary>
    GETCARDFLAGPEASYNC_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// Invalid page size
    /// </summary>
    GETCARDFLAGPEASYNC_CORESERVICE_400_INVALID_PAGE_SIZE,

    #endregion

    #region GetBankCard

    /// <summary>
    /// Invalid page
    /// </summary>
    GETBANKCARDASYNC_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// Invalid pageSize
    /// </summary>
    GETBANKCARDASYNC_CORESERVICE_400_INVALID_PAGE_SIZE,

    /// <summary>
    /// Empty email
    /// </summary>
    GETBANKCARDASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email
    /// </summary>
    GETBANKCARDASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid bank id
    /// </summary>
    GETBANKCARDASYNC_CORESERVICE_400_INVALID_BANK_ID,

    /// <summary>
    /// Invalid card type
    /// </summary>
    GETBANKCARDASYNC_CORESERVICE_400_INVALID_CARD_TYPE,

    /// <summary>
    /// Invalid card flag
    /// </summary>
    GETBANKCARDASYNC_CORESERVICE_400_INVALID_CARD_FLAG,

    #endregion

    #region GetUserCard

    /// <summary>
    /// Invalid page size
    /// </summary>
    GETUSERCARDASYNC_CORESERVICE_400_INVALID_PAGE_SIZE,

    /// <summary>
    /// Invalid page
    /// </summary>
    GETUSERCARDASYNC_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// Invalid page size
    /// </summary>
    GETUSERCARDASYNC_CORESERVICE_400_INVALID_BANK_ID,

    /// <summary>
    /// Invalid Flag
    /// </summary>
    GETUSERCARDASYNC_CORESERVICE_400_INVALID_FLAG,

    /// <summary>
    /// User not found
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    GETUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND,

    #endregion

    #region PostUserCard

    /// <summary>
    /// Empty email
    /// </summary>
    POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email
    /// </summary>
    POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid bank
    /// </summary>
    POSTUSERCARDASYNC_CORESERVICE_400_INVALID_BANK,

    /// <summary>
    /// Invalid bank card
    /// </summary>
    POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARD,

    /// <summary>
    /// Invalid card name
    /// </summary>
    POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARDNAME,

    /// <summary>
    /// Invalid expire date
    /// </summary>
    POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIREDAT,

    /// <summary>
    /// Bank not found
    /// </summary>
    [Description("There isn't any Bank with that id, try again with another one.")]
    POSTUSERCARDASYNC_CORESERVICE_404_BANK_NOT_FOUND,

    /// <summary>
    /// Card not found
    /// </summary>
    [Description("There isn't any Card with that id and bank, try again with another one.")]
    POSTUSERCARDASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND,

    /// <summary>
    /// User not found
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    POSTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// There was an error during the process, try again later.
    /// </summary>
    [Description("There was an error during the process, try again later.")]
    POSTUSERCARDASYNC_CORESERVICE_400_CARD_NOT_CREATED,

    /// <summary>
    /// There is already a user with this card.
    /// </summary>
    [Description("There is already a user with this card.")]
    POSTUSERCARDASYNC_CORESERVICE_400_USER_CARD_ALREADY_EXISTS,

    /// <summary>
    /// Created user card with sucess.
    /// </summary>
    [Description("Created user card with sucess.")]
    POSTUSERCARDASYNC_CORESERVICE_200_CARD_CREATED,

    #endregion

    #region PostUserGoal

    /// <summary>
    /// Empty email
    /// </summary>
    POSTUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email
    /// </summary>
    POSTUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid name
    /// </summary>
    POSTUSERGOALASYNC_CORESERVICE_400_INVALID_NAME,

    /// <summary>
    /// Empty name
    /// </summary>
    POSTUSERGOALASYNC_CORESERVICE_400_EMPTY_NAME,

    /// <summary>
    /// Invalid amount
    /// </summary>
    POSTUSERGOALASYNC_CORESERVICE_400_INVALID_AMOUNT,

    /// <summary>
    /// Invalid expired_at
    /// </summary>
    POSTUSERGOALASYNC_CORESERVICE_400_INVALID_EXPIRED_AT,

    /// <summary>
    /// User not found
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    POSTUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Already exists an active goal for the user with this name.
    /// </summary>
    [Description("Already exist an active goal for the user with this name.")]
    POSTUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST,

    /// <summary>
    /// Created goal.
    /// </summary>
    [Description("Created goal.")]
    POSTUSERGOALASYNC_CORESERVICE_200_GOAL_CREATED,

    #endregion

    #region GetUserGoal

    #endregion

    /// <summary>
    /// Page invalid
    /// </summary>
    GETUSERGOALASYNC_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// PageSize invalid
    /// </summary>
    GETUSERGOALASYNC_CORESERVICE_400_INVALID_PAGESIZE,

    /// <summary>
    /// User not found
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    GETUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND,

    #region PostUserCategory

    /// <summary>
    /// Empty email
    /// </summary>
    POSTUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email
    /// </summary>
    POSTUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Empty name
    /// </summary>
    POSTUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_NAME,

    /// <summary>
    /// Invalid name
    /// </summary>
    POSTUSERCATEGORYASYNC_CORESERVICE_400_INVALID_NAME,

    /// <summary>
    /// Invalid parent category id
    /// </summary>
    POSTUSERCATEGORYASYNC_CORESERVICE_400_INVALID_PARENTCATEGORY,

    /// <summary>
    /// Invalid goal
    /// </summary>
    POSTUSERCATEGORYASYNC_CORESERVICE_400_INVALID_GOAL,

    /// <summary>
    /// User not found
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    POSTUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// There isn't any valid perant category with this id, try again with another one.
    /// </summary>
    [Description("There isn't any valid parent category with this id, try again with another one.")]
    POSTUSERCATEGORYASYNC_CORESERVICE_404_PARENTCATEGORY_NOT_FOUND,


    /// <summary>
    /// Already exists an active category for the user with this name.
    /// </summary>
    [Description("Already exist an active category for the user with this name.")]
    POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ALREADY_EXIST,

    /// <summary>
    /// You may only create a category with a goal or a parent category.
    /// </summary>
    [Description("You may only create a category with a goal or a parent category.")]
    POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_BE_CREATED_WITH_ONE_GOAL_OR_PARENT,

    /// <summary>
    /// Created with sucess.
    /// </summary>
    [Description("Created with sucess.")]
    POSTUSERCATEGORYASYNC_CORESERVICE_200_CREATED,

    #endregion

    #region GetUserCategory

    /// <summary>
    /// Page invalid
    /// </summary>
    GETUSERCATEGORYASYNC_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// PageSize invalid
    /// </summary>
    GETUSERCATEGORYASYNC_CORESERVICE_400_INVALID_PAGESIZE,

    /// <summary>
    /// User not found
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    GETUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND,

    #endregion

    #region PostPaymentTransaction

    /// <summary>
    /// Empty email.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid card.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CARD,

    /// <summary>
    /// Invalid bank.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_BANK,

    /// <summary>
    /// Invalid Transaction status.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_STATUS,

    /// <summary>
    /// Invalid amount status.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT,

    /// <summary>
    /// Invalid Transaction type.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_TYPE,

    /// <summary>
    /// Invalid scheduler.
    /// </summary>
    [Description("Scheduler identifier must be zero or greater.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER,

    /// <summary>
    /// Invalid situation.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SITUATION,

    /// <summary>
    /// Invalid description.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_DESCRIPTION,

    /// <summary>
    /// Empty description.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_DESCRIPTION,

    /// <summary>
    /// Empty scheduler.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_SCHEDULER,

    /// <summary>
    /// Invalid name.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_NAME,

    /// <summary>
    /// Empty name.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_NAME,

    /// <summary>
    /// Invalid category.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CATEGORY,

    /// <summary>
    /// Empty category.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY,

    /// <summary>
    /// Null pay date.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NULL_PAYDATE,

    /// <summary>
    /// Invalid pay date.
    /// </summary>
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE,

    /// <summary>
    /// Not found a valid user.
    /// </summary>
    [Description("Not found a valid user.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Not found a valid bank for the user.
    /// </summary>
    [Description("Not found a valid bank for the user.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANK_NOT_FOUND,

    /// <summary>
    /// Not found any card with this identification for the user.
    /// </summary>
    [Description("Not found any card with this identification for the user.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND,

    /// <summary>
    /// Not found the type informed.
    /// </summary>
    [Description("Not found the type informed.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_TYPE_NOT_FOUND,

    /// <summary>
    /// Not found the status informed.
    /// </summary>
    [Description("Not found the status informed.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_STATUS_NOT_FOUND,

    /// <summary>
    /// Not found the scheduler informed.
    /// </summary>
    [Description("Not found the status informed.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SCHEDULER_NOT_FOUND,

    /// <summary>
    /// Not found the category informed.
    /// </summary>
    [Description("Not found the category informed.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND,

    /// <summary>
    /// Not found the situation informed.
    /// </summary>
    [Description("Not found the situation informed.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SITUATION_NOT_FOUND,

    /// <summary>
    /// Created.
    /// </summary>
    [Description("Created")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS,

    #endregion

    #region GetPaymentTransactionStatus

    /// <summary>
    /// Page invalid
    /// </summary>
    GETPAYMENTTRANSACTIONSTATUS_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// PageSize invalid
    /// </summary>
    GETPAYMENTTRANSACTIONSTATUS_CORESERVICE_400_INVALID_PAGESIZE,

    #endregion

    #region GetPaymentTransactionType

    /// <summary>
    /// Page invalid
    /// </summary>
    GETPAYMENTTRANSACTIONTYPE_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// PageSize invalid
    /// </summary>
    GETPAYMENTTRANSACTIONTYPE_CORESERVICE_400_INVALID_PAGESIZE,

    #endregion

    #region GetPaymentScheduler

    /// <summary>
    /// Page invalid
    /// </summary>
    GETPAYMENTSCHEDULER_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// PageSize invalid
    /// </summary>
    GETPAYMENTSCHEDULER_CORESERVICE_400_INVALID_PAGESIZE,

    #endregion

    #region GetPaymenTransaction

    /// <summary>
    /// Page invalid
    /// </summary>
    GETPAYMENTTRANSACTION_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// PageSize invalid
    /// </summary>
    GETPAYMENTTRANSACTION_CORESERVICE_400_INVALID_PAGESIZE,

    /// <summary>
    /// Not found a valid user.
    /// </summary>
    [Description("Not found a valid user.")]
    GETPAYMENTTRANSACTION_CORESERVICE_404_USER_NOT_FOUND,

    #endregion

    #region GetPaymentTransactionSituation

    /// <summary>
    /// Page invalid
    /// </summary>
    GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_400_INVALID_PAGE,

    /// <summary>
    /// PageSize invalid
    /// </summary>
    GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_400_INVALID_PAGESIZE,

    #endregion

    #region GetUserDetails

    /// <summary>
    /// Empty email
    /// </summary>
    GETUSERDETAILSYASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email
    /// </summary>
    GETUSERDETAILSYASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Please validate the user.
    /// </summary>
    [Description("Please validate the user.")]
    GETUSERDETAILSYASYNC_CORESERVICE_404_USER_NOT_FOUND,

    #endregion

    #region 

    /// <summary>
    /// Please validate the user.
    /// </summary>
    [Description("Please validate the user.")]
    PATCHUSERASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Budget warning null.
    /// </summary>
    PATCHUSERASYNC_CORESERVICE_400_BUDGET_NULL,

    /// <summary>
    /// Name empty or null
    /// </summary>
    PATCHUSERASYNC_CORESERVICE_400_FULLNAME_NULL_OR_EMPTY,

    /// <summary>
    /// Invalid phone, must be null or with size equals to 11 => 11 11111 1111
    /// </summary>
    PATCHUSERASYNC_CORESERVICE_400_PHONE_INVALID,

    /// <summary>
    /// There was an error during updated the user settings.
    /// </summary>
    [Description("There was an error during updated the user settings.")]
    PATCHUSERASYNC_CORESERVICE_400_NOTUPDATED,

    /// <summary>
    /// Updated with sucess.
    /// </summary>
    [Description("Updated with success.")]
    PATCHUSERASYNC_CORESERVICE_200_UPDATED,

    #endregion

    #region PutUserBanks

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid bank identifier.
    /// </summary>
    [Description("Bank identifier must be greater than zero.")]
    PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_ID,

    /// <summary>
    /// Empty nickname.
    /// </summary>
    [Description("Nickname must not be empty.")]
    PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_NICKNAME,

    /// <summary>
    /// Invalid nickname length.
    /// </summary>
    [Description("Nickname must be at most 150 characters.")]
    PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_NICKNAME,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    PUTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Active user bank account not found.
    /// </summary>
    [Description("Not found an active bank account for this user with the provided bank identifier.")]
    PUTUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND,

    /// <summary>
    /// Failed to update user bank account.
    /// </summary>
    [Description("There was an error while updating the user bank account.")]
    PUTUSERBANKSASYNC_CORESERVICE_400_NOT_UPDATED,

    /// <summary>
    /// User bank account updated successfully.
    /// </summary>
    [Description("User bank account updated successfully.")]
    PUTUSERBANKSASYNC_CORESERVICE_200_UPDATED,

    #endregion

    #region PutUserCard

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid user bank card identifier.
    /// </summary>
    [Description("User bank card identifier must be greater than zero.")]
    PUTUSERCARDASYNC_CORESERVICE_400_INVALID_ID,

    /// <summary>
    /// Empty card nickname.
    /// </summary>
    [Description("Card nickname must not be empty.")]
    PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_NICKNAME,

    /// <summary>
    /// Invalid card nickname length.
    /// </summary>
    [Description("Card nickname must be at most 150 characters.")]
    PUTUSERCARDASYNC_CORESERVICE_400_INVALID_NICKNAME,

    /// <summary>
    /// Invalid card expiration date.
    /// </summary>
    [Description("Card expiration date must be a valid future date.")]
    PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIRE_AT,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    PUTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Active user bank card not found.
    /// </summary>
    [Description("Not found an active card for this user with the provided identifier.")]
    PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND,

    /// <summary>
    /// Failed to update user bank card.
    /// </summary>
    [Description("There was an error while updating the user bank card.")]
    PUTUSERCARDASYNC_CORESERVICE_400_NOT_UPDATED,

    /// <summary>
    /// User bank card updated successfully.
    /// </summary>
    [Description("User bank card updated successfully.")]
    PUTUSERCARDASYNC_CORESERVICE_200_UPDATED,

    #endregion

    #region PatchUserGoal

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid goal identifier.
    /// </summary>
    [Description("Goal identifier must be greater than zero.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_ID,

    /// <summary>
    /// No updatable fields provided.
    /// </summary>
    [Description("At least one updatable field must be provided.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE,

    /// <summary>
    /// Empty goal name.
    /// </summary>
    [Description("Goal name must not be empty when provided.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_NAME,

    /// <summary>
    /// Invalid goal name length.
    /// </summary>
    [Description("Goal name must be between 2 and 99 characters.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_NAME,

    /// <summary>
    /// Invalid goal description length.
    /// </summary>
    [Description("Goal description must be at most 255 characters.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_DESCRIPTION,

    /// <summary>
    /// Invalid goal amount.
    /// </summary>
    [Description("Goal amount must be greater than zero.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_AMOUNT,

    /// <summary>
    /// Invalid percentage goal amount.
    /// </summary>
    [Description("Goal percentage amount must be between 1 and 100.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_PERCENT_AMOUNT,

    /// <summary>
    /// Invalid goal expiration date.
    /// </summary>
    [Description("Goal expiration date must be a future date.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_EXPIRE_AT,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    PATCHUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Active user goal not found.
    /// </summary>
    [Description("Not found an active goal for this user with the provided identifier.")]
    PATCHUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND,

    /// <summary>
    /// Active goal with same name already exists for this user.
    /// </summary>
    [Description("Already exist an active goal for the user with this name.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST,

    /// <summary>
    /// Failed to update user goal.
    /// </summary>
    [Description("There was an error while updating the user goal.")]
    PATCHUSERGOALASYNC_CORESERVICE_400_NOT_UPDATED,

    /// <summary>
    /// User goal updated successfully.
    /// </summary>
    [Description("User goal updated successfully.")]
    PATCHUSERGOALASYNC_CORESERVICE_200_UPDATED,

    #endregion

    #region PatchUserCategory

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid category identifier.
    /// </summary>
    [Description("Category identifier must be greater than zero.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID,

    /// <summary>
    /// No updatable fields provided.
    /// </summary>
    [Description("At least one updatable field must be provided.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE,

    /// <summary>
    /// Empty category name.
    /// </summary>
    [Description("Category name must not be empty when provided.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_NAME,

    /// <summary>
    /// Invalid category name length.
    /// </summary>
    [Description("Category name must be between 2 and 99 characters.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_NAME,

    /// <summary>
    /// Invalid category description length.
    /// </summary>
    [Description("Category description must be at most 255 characters.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_DESCRIPTION,

    /// <summary>
    /// Invalid goal identifier.
    /// </summary>
    [Description("Goal identifier must be zero or greater.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_GOAL,

    /// <summary>
    /// Invalid parent category identifier.
    /// </summary>
    [Description("Parent category identifier must be zero or greater.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_PARENT_CATEGORY,

    /// <summary>
    /// Category must belong exclusively to a goal or a parent category.
    /// </summary>
    [Description("A category must have either a goal or a parent category, never both or neither.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT,

    /// <summary>
    /// Category cannot reference itself as parent.
    /// </summary>
    [Description("A category cannot reference itself as its parent category.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_SELF_PARENT_NOT_ALLOWED,

    /// <summary>
    /// Circular parent category hierarchy detected.
    /// </summary>
    [Description("Circular parent category hierarchy is not allowed.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_CIRCULAR_PARENT_NOT_ALLOWED,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Active user category not found.
    /// </summary>
    [Description("Not found an active category for this user with the provided identifier.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND,

    /// <summary>
    /// Active goal not found for user.
    /// </summary>
    [Description("Not found an active goal for this user with the provided identifier.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_404_GOAL_NOT_FOUND,

    /// <summary>
    /// Active parent category not found for user.
    /// </summary>
    [Description("There isn't any valid parent category with this id, try again with another one.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_404_PARENT_CATEGORY_NOT_FOUND,

    /// <summary>
    /// Active category with same name already exists for this user.
    /// </summary>
    [Description("Already exist an active category for the user with this name.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ALREADY_EXIST,

    /// <summary>
    /// Failed to update user category.
    /// </summary>
    [Description("There was an error while updating the user category.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_400_NOT_UPDATED,

    /// <summary>
    /// User category updated successfully.
    /// </summary>
    [Description("User category updated successfully.")]
    PATCHUSERCATEGORYASYNC_CORESERVICE_200_UPDATED,

    #endregion

    #region PatchPaymentTransaction

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid transaction UUID identifier.
    /// </summary>
    [Description("Transaction identifier must be a valid non-empty UUID.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID,

    /// <summary>
    /// No updatable fields provided.
    /// </summary>
    [Description("At least one updatable field must be provided.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE,

    /// <summary>
    /// Invalid transaction status identifier.
    /// </summary>
    [Description("Transaction status identifier must be greater than zero.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_STATUS,

    /// <summary>
    /// Invalid transaction situation identifier.
    /// </summary>
    [Description("Transaction situation identifier must be greater than zero.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SITUATION,

    /// <summary>
    /// Invalid transaction type identifier.
    /// </summary>
    [Description("Transaction type identifier must be greater than zero.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_TYPE,

    /// <summary>
    /// Invalid bank identifier.
    /// </summary>
    [Description("Bank identifier must be greater than zero.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_BANK,

    /// <summary>
    /// Invalid card identifier.
    /// </summary>
    [Description("Card identifier must be zero or greater.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CARD,

    /// <summary>
    /// Invalid scheduler identifier.
    /// </summary>
    [Description("Scheduler identifier must be greater than -1.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER,

    /// <summary>
    /// Invalid transaction amount.
    /// </summary>
    [Description("Transaction amount must be at least 0.01.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT,

    /// <summary>
    /// Empty transaction name.
    /// </summary>
    [Description("Transaction name must not be empty when provided.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_NAME,

    /// <summary>
    /// Invalid transaction name length.
    /// </summary>
    [Description("Transaction name must be at most 150 characters.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_NAME,

    /// <summary>
    /// Invalid transaction description length.
    /// </summary>
    [Description("Transaction description must be at most 255 characters.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_DESCRIPTION,

    /// <summary>
    /// Empty category name.
    /// </summary>
    [Description("Category name must not be empty when provided.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY,

    /// <summary>
    /// Invalid category name length.
    /// </summary>
    [Description("Category name must be at most 150 characters.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CATEGORY,

    /// <summary>
    /// Invalid payment date.
    /// </summary>
    [Description("Payment date must be a valid date after 1900-01-01.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("Not found a valid user.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Payment transaction not found for user.
    /// </summary>
    [Description("Not found a payment transaction for this user with the provided identifier.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND,

    /// <summary>
    /// User bank not found.
    /// </summary>
    [Description("Not found a valid bank for the user.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANK_NOT_FOUND,

    /// <summary>
    /// User bank card not found.
    /// </summary>
    [Description("Not found any card with this identification for the user.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND,

    /// <summary>
    /// Transaction type not found.
    /// </summary>
    [Description("Not found the type informed.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_TYPE_NOT_FOUND,

    /// <summary>
    /// Transaction status not found.
    /// </summary>
    [Description("Not found the status informed.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_STATUS_NOT_FOUND,

    /// <summary>
    /// Scheduler type not found.
    /// </summary>
    [Description("Not found the scheduler informed.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SCHEDULER_NOT_FOUND,

    /// <summary>
    /// Category not found for user.
    /// </summary>
    [Description("Not found the category informed.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND,

    /// <summary>
    /// Transaction situation not found.
    /// </summary>
    [Description("Not found the situation informed.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SITUATION_NOT_FOUND,

    /// <summary>
    /// Failed to update payment transaction.
    /// </summary>
    [Description("There was an error while updating the payment transaction.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_UPDATED,

    /// <summary>
    /// Payment transaction updated successfully.
    /// </summary>
    [Description("Payment transaction updated successfully.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED,

    #endregion

    #region DeleteUserBanks

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Empty bank name.
    /// </summary>
    [Description("Bank name must not be empty.")]
    DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME,

    /// <summary>
    /// Invalid bank name length.
    /// </summary>
    [Description("Bank name must be at most 150 characters.")]
    DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_NAME,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    DELETEUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Active user bank account not found.
    /// </summary>
    [Description("Not found an active bank account for this user with the provided bank name.")]
    DELETEUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND,

    /// <summary>
    /// Failed to remove user bank account.
    /// </summary>
    [Description("There was an error while removing the user bank account.")]
    DELETEUSERBANKSASYNC_CORESERVICE_400_NOT_DELETED,

    /// <summary>
    /// User bank account removed successfully.
    /// </summary>
    [Description("User bank account removed successfully.")]
    DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED,

    #endregion

    #region DeleteUserCard

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    DELETEUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid user bank card identifier.
    /// </summary>
    [Description("User bank card identifier must be greater than zero.")]
    DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_ID,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    DELETEUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Active user bank card not found.
    /// </summary>
    [Description("Not found an active card for this user with the provided identifier.")]
    DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND,

    /// <summary>
    /// Failed to remove user bank card.
    /// </summary>
    [Description("There was an error while removing the user bank card.")]
    DELETEUSERCARDASYNC_CORESERVICE_400_NOT_DELETED,

    /// <summary>
    /// User bank card removed successfully.
    /// </summary>
    [Description("User bank card removed successfully.")]
    DELETEUSERCARDASYNC_CORESERVICE_200_DELETED,

    #endregion

    #region DeleteUserGoal

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    DELETEUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid goal identifier.
    /// </summary>
    [Description("Goal identifier must be greater than zero.")]
    DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_ID,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    DELETEUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Active user goal not found.
    /// </summary>
    [Description("Not found an active goal for this user with the provided identifier.")]
    DELETEUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND,

    /// <summary>
    /// Failed to remove user goal.
    /// </summary>
    [Description("There was an error while removing the user goal.")]
    DELETEUSERGOALASYNC_CORESERVICE_400_NOT_DELETED,

    /// <summary>
    /// User goal removed successfully.
    /// </summary>
    [Description("User goal removed successfully.")]
    DELETEUSERGOALASYNC_CORESERVICE_200_DELETED,

    #endregion

    #region DeleteUserCategory

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    DELETEUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid category identifier.
    /// </summary>
    [Description("Category identifier must be greater than zero.")]
    DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("There isn't any user with that email, try again with another one.")]
    DELETEUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Active user category not found.
    /// </summary>
    [Description("Not found an active category for this user with the provided identifier.")]
    DELETEUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND,

    /// <summary>
    /// Failed to remove user category.
    /// </summary>
    [Description("There was an error while removing the user category.")]
    DELETEUSERCATEGORYASYNC_CORESERVICE_400_NOT_DELETED,

    /// <summary>
    /// User category removed successfully.
    /// </summary>
    [Description("User category removed successfully.")]
    DELETEUSERCATEGORYASYNC_CORESERVICE_200_DELETED,

    #endregion

    #region DeletePaymentTransaction

    /// <summary>
    /// Empty email.
    /// </summary>
    [Description("Email must not be empty.")]
    DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// Invalid email.
    /// </summary>
    [Description("Email is invalid.")]
    DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Invalid transaction UUID identifier.
    /// </summary>
    [Description("Transaction identifier must be a valid non-empty UUID.")]
    DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID,

    /// <summary>
    /// User not found.
    /// </summary>
    [Description("Not found a valid user.")]
    DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Payment transaction not found for user.
    /// </summary>
    [Description("Not found a payment transaction for this user with the provided identifier.")]
    DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND,

    /// <summary>
    /// Payment transaction is already cancelled.
    /// </summary>
    [Description("This payment transaction is already cancelled.")]
    DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED,

    /// <summary>
    /// Failed to cancel payment transaction.
    /// </summary>
    [Description("There was an error while cancelling the payment transaction.")]
    DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_DELETED,

    /// <summary>
    /// Payment transaction cancelled successfully.
    /// </summary>
    [Description("Payment transaction cancelled successfully.")]
    DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED,

    #endregion

    #region PaymentCardBankValidation

    /// <summary>
    /// User bank card does not belong to the specified bank when creating a payment transaction.
    /// </summary>
    [Description("Not found any card with this identification for the user in this bank.")]
    POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_FOR_THIS_BANK,

    /// <summary>
    /// Existing transaction card was not found or is inactive when changing the transaction bank.
    /// </summary>
    [Description("Not found a valid bank for the transaction card.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND,

    /// <summary>
    /// User bank card does not belong to the effective bank when updating a payment transaction.
    /// </summary>
    [Description("Not found any card with this identification and bank for the user.")]
    PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK,

    #endregion

    #region EndpointSuccessCodes

    /// <summary>
    /// Standard user login succeeded.
    /// </summary>
    [Description("User authenticated successfully.")]
    POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS,

    /// <summary>
    /// SSO user login succeeded.
    /// </summary>
    [Description("User authenticated via SSO successfully.")]
    POSTLOGINUSERSSOASYNC_AUTHSERVICE_200_SUCCESS,

    /// <summary>
    /// Signup terms retrieved successfully.
    /// </summary>
    [Description("Signup terms retrieved successfully.")]
    GETACCEPTTERMSASYNC_AUTHSERVICE_200_SUCCESS,

    /// <summary>
    /// Banks retrieved successfully.
    /// </summary>
    [Description("Banks retrieved successfully.")]
    GETBANKSASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// Bank cards retrieved successfully.
    /// </summary>
    [Description("Bank cards retrieved successfully.")]
    GETBANKCARDASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// Card types retrieved successfully.
    /// </summary>
    [Description("Card types retrieved successfully.")]
    GETCARDTYPEASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// Card flags retrieved successfully.
    /// </summary>
    [Description("Card flags retrieved successfully.")]
    GETCARDFLAGASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// User bank accounts retrieved successfully.
    /// </summary>
    [Description("User bank accounts retrieved successfully.")]
    GETUSERBANKSASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// User bank cards retrieved successfully.
    /// </summary>
    [Description("User bank cards retrieved successfully.")]
    GETUSERCARDASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// User goals retrieved successfully.
    /// </summary>
    [Description("User goals retrieved successfully.")]
    GETUSERGOALASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// User categories retrieved successfully.
    /// </summary>
    [Description("User categories retrieved successfully.")]
    GETUSERCATEGORYASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// User details retrieved successfully.
    /// </summary>
    [Description("User details retrieved successfully.")]
    GETUSERDETAILSASYNC_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// Payment transaction statuses retrieved successfully.
    /// </summary>
    [Description("Payment transaction statuses retrieved successfully.")]
    GETPAYMENTTRANSACTIONSTATUS_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// Payment transaction types retrieved successfully.
    /// </summary>
    [Description("Payment transaction types retrieved successfully.")]
    GETPAYMENTTRANSACTIONTYPE_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// Payment scheduler types retrieved successfully.
    /// </summary>
    [Description("Payment scheduler types retrieved successfully.")]
    GETPAYMENTSCHEDULER_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// Payment transactions retrieved successfully.
    /// </summary>
    [Description("Payment transactions retrieved successfully.")]
    GETPAYMENTTRANSACTION_CORESERVICE_200_SUCCESS,

    /// <summary>
    /// Payment transaction situations retrieved successfully.
    /// </summary>
    [Description("Payment transaction situations retrieved successfully.")]
    GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_200_SUCCESS,

    #endregion

    #region HealthCheck

    /// <summary>
    /// Auth service health check succeeded.
    /// </summary>
    [Description("Auth service is alive.")]
    HEALTHCHECK_AUTHSERVICE_200_ALIVE,

    /// <summary>
    /// Auth PostgreSQL main node health check succeeded.
    /// </summary>
    [Description("Auth PostgreSQL main node is healthy.")]
    HEALTHCHECK_AUTHSERVICE_200_PGSQL_MAIN_NODE_OK,

    /// <summary>
    /// Auth PostgreSQL main node health check failed.
    /// </summary>
    [Description("Auth PostgreSQL main node is unavailable.")]
    HEALTHCHECK_AUTHSERVICE_400_PGSQL_MAIN_NODE_UNAVAILABLE,

    /// <summary>
    /// Auth PostgreSQL replica node health check succeeded.
    /// </summary>
    [Description("Auth PostgreSQL replica node is healthy.")]
    HEALTHCHECK_AUTHSERVICE_200_PGSQL_REPLICA_NODE_OK,

    /// <summary>
    /// Auth PostgreSQL replica node health check failed.
    /// </summary>
    [Description("Auth PostgreSQL replica node is unavailable.")]
    HEALTHCHECK_AUTHSERVICE_400_PGSQL_REPLICA_NODE_UNAVAILABLE,

    /// <summary>
    /// Auth Redis cache main node health check succeeded.
    /// </summary>
    [Description("Auth Redis cache main node is healthy.")]
    HEALTHCHECK_AUTHSERVICE_200_CACHE_MAIN_NODE_OK,

    /// <summary>
    /// Auth Redis cache main node health check failed.
    /// </summary>
    [Description("Auth Redis cache main node is unavailable.")]
    HEALTHCHECK_AUTHSERVICE_400_CACHE_MAIN_NODE_UNAVAILABLE,

    /// <summary>
    /// Auth SMTP test email sent successfully.
    /// </summary>
    [Description("Test email sent successfully.")]
    HEALTHCHECK_AUTHSERVICE_200_SMTP_SENT,

    /// <summary>
    /// Core service health check succeeded.
    /// </summary>
    [Description("Core service is alive.")]
    HEALTHCHECK_CORESERVICE_200_ALIVE,

    /// <summary>
    /// Core PostgreSQL main node health check succeeded.
    /// </summary>
    [Description("Core PostgreSQL main node is healthy.")]
    HEALTHCHECK_CORESERVICE_200_PGSQL_MAIN_NODE_OK,

    /// <summary>
    /// Core PostgreSQL main node health check failed.
    /// </summary>
    [Description("Core PostgreSQL main node is unavailable.")]
    HEALTHCHECK_CORESERVICE_400_PGSQL_MAIN_NODE_UNAVAILABLE,

    /// <summary>
    /// Core PostgreSQL replica node health check succeeded.
    /// </summary>
    [Description("Core PostgreSQL replica node is healthy.")]
    HEALTHCHECK_CORESERVICE_200_PGSQL_REPLICA_NODE_OK,

    /// <summary>
    /// Core PostgreSQL replica node health check failed.
    /// </summary>
    [Description("Core PostgreSQL replica node is unavailable.")]
    HEALTHCHECK_CORESERVICE_400_PGSQL_REPLICA_NODE_UNAVAILABLE,

    #endregion

    #region GlobalApiPipeline

    /// <summary>
    /// Request payload or query parameter model binding failed.
    /// </summary>
    [Description("The request payload or query parameters are invalid.")]
    API_400_INVALID_REQUEST_MODEL,

    /// <summary>
    /// Fallback validation error when a validator failure has no mapped enum error code.
    /// </summary>
    [Description("One or more validation errors occurred.")]
    API_400_VALIDATION_ERROR,

    /// <summary>
    /// Authentication is required or the provided bearer token is invalid.
    /// </summary>
    [Description("Authentication is required or the provided token is invalid.")]
    API_401_UNAUTHORIZED,

    /// <summary>
    /// Authenticated caller does not have permission to access the requested resource.
    /// </summary>
    [Description("You do not have permission to access this resource.")]
    API_403_FORBIDDEN,

    /// <summary>
    /// An unhandled server error occurred while processing the request.
    /// </summary>
    [Description("Ops, our system could may be with problems, try again later.")]
    API_500_INTERNAL_SERVER_ERROR,

    #endregion

    #region AnalyticsHealthCheck

    /// <summary>
    /// Analytics service health check succeeded.
    /// </summary>
    [Description("Analytics service is alive.")]
    HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE,

    #endregion

    #region AnalyticsPaymentSummaryBalance

    /// <summary>
    /// User email extracted from the JWT token is null or empty.
    /// </summary>
    [Description("User email from token cannot be empty.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// User email extracted from the JWT token does not match a valid email format.
    /// </summary>
    [Description("User email from token is invalid.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Page query parameter is less than or equal to zero.
    /// </summary>
    [Description("Page must be greater than 0.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE,

    /// <summary>
    /// Page size query parameter is outside the permitted range of 1 to 50.
    /// </summary>
    [Description("Page size must be between 1 and 50.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE,

    /// <summary>
    /// Start date query parameter (from_date) is missing.
    /// </summary>
    [Description("Start date (from_date) is required.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE,

    /// <summary>
    /// End date query parameter (to_date) is missing.
    /// </summary>
    [Description("End date (to_date) is required.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE,

    /// <summary>
    /// Start date (from_date) is greater than end date (to_date).
    /// </summary>
    [Description("Start date (from_date) cannot be greater than end date (to_date).")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_DATE_RANGE,

    /// <summary>
    /// Requested date range between from_date and to_date exceeds the maximum allowed window of 1 year.
    /// </summary>
    [Description("Date range cannot exceed 1 year.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_RANGE,

    /// <summary>
    /// Request included one or more query parameters outside the allowed set (page, page_size, from_date, to_date).
    /// </summary>
    [Description("Only page, page_size, from_date, and to_date query parameters are allowed.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER,

    /// <summary>
    /// Active user corresponding to the JWT token email was not found in the Auth read-replica database.
    /// </summary>
    [Description("Active user not found for the provided token email.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Payment summary balance was retrieved successfully.
    /// </summary>
    [Description("Payment summary balance retrieved successfully.")]
    GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS,

    #endregion

    #region AnalyticsPaymentSummaryGoals

    /// <summary>
    /// User email extracted from the JWT token is null or empty.
    /// </summary>
    [Description("User email from token cannot be empty.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL,

    /// <summary>
    /// User email extracted from the JWT token does not match a valid email format.
    /// </summary>
    [Description("User email from token is invalid.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL,

    /// <summary>
    /// Page query parameter is less than or equal to zero.
    /// </summary>
    [Description("Page must be greater than 0.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE,

    /// <summary>
    /// Page size query parameter is outside the permitted range of 1 to 50.
    /// </summary>
    [Description("Page size must be between 1 and 50.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE,

    /// <summary>
    /// Transaction status identifier query parameter (transaction_status_id) is not a valid EnumTransactionStatus member.
    /// </summary>
    [Description("Transaction status identifier is invalid.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID,

    /// <summary>
    /// Transaction situation identifier query parameter (transaction_situation_id) is not a valid EnumTransactionSituation member.
    /// </summary>
    [Description("Transaction situation identifier is invalid.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID,

    /// <summary>
    /// Start period query parameter (start_period) is null or empty.
    /// </summary>
    [Description("Start period (start_period) is required.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD,

    /// <summary>
    /// Start period query parameter (start_period) does not match the strict YYYY-MM format.
    /// </summary>
    [Description("Start period (start_period) must be in YYYY-MM format.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT,

    /// <summary>
    /// End period query parameter (end_period) is null or empty.
    /// </summary>
    [Description("End period (end_period) is required.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD,

    /// <summary>
    /// End period query parameter (end_period) does not match the strict YYYY-MM format.
    /// </summary>
    [Description("End period (end_period) must be in YYYY-MM format.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT,

    /// <summary>
    /// Request included one or more query parameters outside the allowed set (page, page_size, transaction_status_id, transaction_situation_id, start_period, end_period).
    /// </summary>
    [Description("Only page, page_size, transaction_status_id, transaction_situation_id, start_period, and end_period query parameters are allowed.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER,

    /// <summary>
    /// Start period (start_period) is greater than end period (end_period).
    /// </summary>
    [Description("Start period (start_period) cannot be greater than end period (end_period).")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PERIOD_RANGE,

    /// <summary>
    /// Requested monthly window between start_period and end_period exceeds the maximum allowed limit of 12 grouped months.
    /// </summary>
    [Description("Requested period cannot exceed 12 grouped months.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_MONTHS,

    /// <summary>
    /// Start period (start_period) is older than the maximum allowed lookback of 2 years from the current month.
    /// </summary>
    [Description("Start period (start_period) cannot be older than 2 years from the current month.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_LOOKBACK,

    /// <summary>
    /// Active user corresponding to the JWT token email was not found in the Auth read-replica database.
    /// </summary>
    [Description("Active user not found for the provided token email.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND,

    /// <summary>
    /// Payment summary by active goals was retrieved successfully.
    /// </summary>
    [Description("Payment summary goals retrieved successfully.")]
    GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS,

    #endregion
}
