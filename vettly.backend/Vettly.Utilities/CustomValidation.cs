// <copyright file="CustomValidation.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Utilities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public static class CustomValidation
    {
        public static readonly ValidationMessage Successful = new() { Code = 200, Messages = ["Request was successful."] };
        public static readonly ValidationMessage Created = new() { Code = 201, Messages = ["The request has been fulfilled and a new resource was created."] };
        public static readonly ValidationMessage NoContent = new() { Code = 204, Messages = [] };
        public static readonly ValidationMessage BadRequest = new() { Code = 400, Messages = ["The request could not be understood by the server, please refactor and try again."] };
        public static readonly ValidationMessage Unauthorized = new() { Code = 401, Messages = ["The user is not authorized. Please check if you have the right permissions."] };
        public static readonly ValidationMessage NoHireCredits = new() { Code = 402, Messages = ["You have no hire credits. Please purchase or upgrade your employer subscription to send hire requests."] };
        public static readonly ValidationMessage Forbidden = new() { Code = 403, Messages = ["User is not authorized to perform the operation"] };
        public static readonly ValidationMessage NotFound = new() { Code = 404, Messages = ["The requested resource could not be found but may be available again in the future."] };
        public static readonly ValidationMessage Conflict = new() { Code = 409, Messages = ["The record in transact conflicts with the existing record, please use a different name."] };
        public static readonly ValidationMessage InternalServerError = new() { Code = 500, Messages = ["The server encountered an unexpected condition which prevented it from fulfilling the request. Please try again or contact the administrator"] };
        public static readonly List<string> Removing = ["An error has occurred while removing a record, see details."];
        public static readonly List<string> Saving = ["an error has occurred while creating a record, see details."];
        public static readonly List<string> Loading = ["an error has occurred while loading one or more records, see details."];
        public static readonly List<string> Duplicated = ["a conflict occurred while saving the record. the record already exists"];
        public static readonly List<string> Authenticate = ["an error occurred while authenticating user"];
    }
}
