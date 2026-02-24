﻿using BusinessLayer.Commands;
using Mapster;
using Meracq.Net.Sdk.Auth;

namespace WebApi.Maps
{
    public class UserAuthorizationClaimsMaps : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.When((srcType, destType, _) =>
                    srcType == typeof(UserAuthorizationClaims) 
                    && typeof(AuthorizedCommandsBase).IsAssignableFrom(destType))
                .Map(nameof(AuthorizedCommandsBase.Claims),
                     (UserAuthorizationClaims src) => src);
        }
    }
}