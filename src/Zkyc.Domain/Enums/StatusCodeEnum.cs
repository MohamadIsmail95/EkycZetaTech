using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Domain.Enums
{
    public enum StatusCodeEnum
    {
        EMAIL_ALREADY_EXISTS = 409,
        ORG_NAME_TAKEN = 409,
        PUBLIC_EMAIL_DOMAIN = 422,
        WEAK_PASSWORD = 422,
        RATE_LIMITED = 429,
        VALIDATION_ERROR = 400,
        INVALID_TOKEN = 400,
        TOKEN_EXPIRED = 410,
        ALREADY_VERIFIED = 409,
        EMAIL_NOT_FOUND = 404,
        COOLDOWN_ACTIVE = 429,
        UNAUTHORIZED = 401,
        FORBIDDEN = 403,
        INVALID_CREDENTIALS = 401,
        EMAIL_NOT_VERIFIED = 403,
        INVALID_REFRESH_TOKEN = 401,
        TOKEN_REVOKED = 401,
        CLIENT_NOT_FOUND = 404,
    }

}
