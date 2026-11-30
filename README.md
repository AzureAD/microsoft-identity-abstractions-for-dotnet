[![CI](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/actions/workflows/dotnetcore.yml/badge.svg)](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/actions/workflows/dotnetcore.yml) ![Diagrams Synced](https://img.shields.io/badge/Diagrams%20Synced-2025--10--15-blue)

# Microsoft.Identity.Abstractions

Microsoft.Identity.Abstractions contain interfaces and POCO classes used in the Microsoft .NET authentication
libraries (Microsoft.IdentityModel, MSAL.NET and Microsoft.Identity.Web). It exposes concepts in three domains:
- Application and credentials
- Acquire tokens, get authorization headers and call downstream APIs
- Extensibility to bring your own credential providers

## NuGet package

[![NuGet](https://img.shields.io/nuget/v/Microsoft.Identity.Abstractions.svg?style=flat-square&label=nuget&colorB=00b200)](https://www.nuget.org/packages/Microsoft.Identity.Abstractions/)

## Version lifecycle and support matrix

See [Long Term Support policy](./supportPolicy.md) for details.

The following table lists Microsoft.Identity.Abstractions versions currently supported and receiving security fixes.

| Major Version | Last Release | Patch release date  | Support phase|End of support |
| --------------|--------------|--------|------------|--------|
| 9.x           | [![NuGet](https://img.shields.io/nuget/v/Microsoft.Identity.Abstractions.svg?style=flat-square&label=nuget&colorB=00b200)](https://www.nuget.org/packages/Microsoft.Identity.Abstractions/)    |Monthly| Active | Not planned.<br/>✅Supported versions: from 9.0.0 to [![NuGet](https://img.shields.io/nuget/v/Microsoft.Identity.Abstractions.svg?style=flat-square&label=nuget&colorB=00b200)](https://www.nuget.org/packages/Microsoft.Identity.Abstractions/) <br/>⚠️Unsupported versions `< 9.0.0`.|


## Concepts

### For contributors & agents

#### Repository layout

```
├── src/Microsoft.Identity.Abstractions/
│   ├── ApplicationOptions/     # App config, credentials, loaders
│   ├── TokenAcquisition/       # Token interfaces & options
│   ├── DownstreamApi/          # API calling abstractions
│   ├── Results/                # OperationResult pattern
│   └── PublicAPI/              # API tracking (don't edit manually)
├── test/                       # xUnit tests
├── docs/                       # Additional documentation
├── build/                      # Build scripts, signing keys
└── agents.md                   # AI agent guidelines
```

#### Key design principles

1. **Interfaces only** — No implementations in this package
2. **POCO classes for options** — Serializable from `appsettings.json`
3. **Clone pattern** — All options implement `Clone()` for safe overrides
4. **Extensibility via interfaces** — `ICredentialSourceLoader`, `ICustomSignedAssertionProvider`

#### Making changes

| Change Type | Files to Update |
|-------------|-----------------|
| New public API | Source file + `PublicAPI/$(TFM)/PublicAPI.Unshipped.txt` |
| New credential source | `CredentialSource.cs` + `CredentialDescription.cs` + docs |
| New HTTP method variant | `IDownstreamApi.HttpMethods.tt` (template!) |
| README diagrams | Update Mermaid in `README.md` |

#### Running tests

```bash
dotnet test Microsoft.Identity.Abstractions.sln
```

#### Conceptual dependency graph

```mermaid
graph LR
    subgraph "Configuration Layer"
        A[appsettings.json] --> B[IdentityApplicationOptions]
        B --> C[CredentialDescription]
    end
    
    subgraph "Token Layer"
        D[ITokenAcquirerFactory] --> E[ITokenAcquirer]
        E --> F[AcquireTokenResult]
    end
    
    subgraph "API Layer"
        G[IAuthorizationHeaderProvider] --> H["Task&lt;string&gt;"]
        I[IDownstreamApi] --> J[HttpResponseMessage]
    end
    
    B --> D
    C --> E
    E --> G
    G --> I
```

### Overview of the data classes
the following diagram provides an overview of the data classes exposed by Microsoft.Identity.Abstractions

```mermaid
classDiagram
direction TB
   namespace ApplicationOptions {
      class CredentialDescription {
            &lt;&lt;ro&gt;&gt; +string Id
            &lt;&lt;rw&gt;&gt; +CredentialSource SourceType
            &lt;&lt;rw&gt;&gt; +string KeyVaultUrl
            &lt;&lt;rw&gt;&gt; +string CertificateStorePath
            &lt;&lt;rw&gt;&gt; +string CertificateDistinguishedName
            &lt;&lt;rw&gt;&gt; +string KeyVaultCertificateName
            &lt;&lt;rw&gt;&gt; +string CertificateThumbprint
            &lt;&lt;rw&gt;&gt; +string CertificateSubjectName
            &lt;&lt;rw&gt;&gt; +string CertificateDiskPath
            &lt;&lt;rw&gt;&gt; +string CertificatePassword
            &lt;&lt;rw&gt;&gt; +string Base64EncodedValue
            &lt;&lt;rw&gt;&gt; +string ClientSecret
            &lt;&lt;rw&gt;&gt; +string ManagedIdentityClientId
            &lt;&lt;rw&gt;&gt; +string SignedAssertionFileDiskPath
            &lt;&lt;rw&gt;&gt; +AuthorizationHeaderProviderOptions DecryptKeysAuthenticationOptions
            &lt;&lt;rw&gt;&gt; +string TokenExchangeAuthority
            &lt;&lt;rw&gt;&gt; +X509Certificate2 Certificate
            &lt;&lt;rw&gt;&gt; +object CachedValue
            &lt;&lt;rw&gt;&gt; +bool Skip
            &lt;&lt;rw&gt;&gt; +bool UseBoundCredential
            &lt;&lt;ro&gt;&gt; +CredentialType CredentialType
            &lt;&lt;rw&gt;&gt; +string TokenExchangeUrl
            &lt;&lt;rw&gt;&gt; +string CustomSignedAssertionProviderName
            &lt;&lt;rw&gt;&gt; +Dictionary&lt;string, Object&gt; CustomSignedAssertionProviderData
            &lt;&lt;rw&gt;&gt; +string Algorithm
        }
    class CredentialSource { <<enum>>
    Certificate = 0
    KeyVault = 1
    Base64Encoded = 2
    Path = 3
    StoreWithThumbprint = 4
    StoreWithDistinguishedName = 5
    ClientSecret = 6
    SignedAssertionFromManagedIdentity = 7
    SignedAssertionFilePath = 8
    SignedAssertionFromVault = 9
    AutoDecryptKeys = 10
    CustomSignedAssertion = 11
    ManagedCertificate = 12
    StoreWithSubjectName = 13
    }
    class CredentialType { <<enum>>
    Certificate = 0
    Secret = 1
    SignedAssertion = 2
    DecryptKeys = 3
    }
    class IdentityApplicationOptions {
            &lt;&lt;rw&gt;&gt; +string Authority
            &lt;&lt;rw&gt;&gt; +string ClientId
            &lt;&lt;rw&gt;&gt; +bool EnablePiiLogging
            &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraQueryParameters
            &lt;&lt;rw&gt;&gt; +IEnumerable&lt;CredentialDescription&gt; ClientCredentials
            &lt;&lt;rw&gt;&gt; +string Audience
            &lt;&lt;rw&gt;&gt; +IEnumerable&lt;string&gt; Audiences
            &lt;&lt;rw&gt;&gt; +IEnumerable&lt;CredentialDescription&gt; TokenDecryptionCredentials
            &lt;&lt;rw&gt;&gt; +bool AllowWebApiToBeAuthorizedByACL
    }
    class MicrosoftEntraApplicationOptions {
            &lt;&lt;rw&gt;&gt; +string Name
            &lt;&lt;rw&gt;&gt; +string Instance
            &lt;&lt;rw&gt;&gt; +string TenantId
            &lt;&lt;rw&gt;&gt; +string Authority
            &lt;&lt;rw&gt;&gt; +string AppHomeTenantId
            &lt;&lt;rw&gt;&gt; +string AzureRegion
            &lt;&lt;rw&gt;&gt; +IEnumerable&lt;string&gt; ClientCapabilities
            &lt;&lt;rw&gt;&gt; +bool SendX5C
    }
    class MicrosoftIdentityApplicationOptions {
            &lt;&lt;rw&gt;&gt; +bool WithSpaAuthCode
            &lt;&lt;rw&gt;&gt; +string Domain
            &lt;&lt;rw&gt;&gt; +string EditProfilePolicyId
            &lt;&lt;rw&gt;&gt; +string SignUpSignInPolicyId
            &lt;&lt;rw&gt;&gt; +string ResetPasswordPolicyId
            &lt;&lt;ro&gt;&gt; +string DefaultUserFlow
            &lt;&lt;rw&gt;&gt; +string ResetPasswordPath
            &lt;&lt;rw&gt;&gt; +string ErrorPath
    }
 }

namespace TokenAcquisition {
    class AcquireTokenOptions {
           +AcquireTokenOptions Clone()
            &lt;&lt;rw&gt;&gt; +string AuthenticationOptionsName
            &lt;&lt;rw&gt;&gt; +Nullable&lt;Guid&gt; CorrelationId
            &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraQueryParameters
            &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, Object&gt; ExtraParameters
            &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraHeaderParameters
            &lt;&lt;rw&gt;&gt; +string Claims
            &lt;&lt;rw&gt;&gt; +string ClaimsFromClient
            &lt;&lt;rw&gt;&gt; +string FmiPath
            &lt;&lt;rw&gt;&gt; +bool ForceRefresh
            &lt;&lt;rw&gt;&gt; +string PopPublicKey
            &lt;&lt;rw&gt;&gt; +string PopClaim
            &lt;&lt;rw&gt;&gt; +ManagedIdentityOptions ManagedIdentity
            &lt;&lt;rw&gt;&gt; +bool RequestOverMtls
            &lt;&lt;rw&gt;&gt; +MtlsBindingStrength MinimumTokenBindingStrength
            &lt;&lt;rw&gt;&gt; +string LongRunningWebApiSessionKey
            &lt;&lt;ro&gt;&gt; +string LongRunningWebApiSessionKeyAuto
            &lt;&lt;rw&gt;&gt; +string Tenant
            &lt;&lt;rw&gt;&gt; +string UserFlow
    }
    class MtlsBindingStrength {
    <<enumeration>>
    None = 0
    Software = 1
    KeyIsolation = 3
    AttestedKeyIsolation = 4
    }
    class AcquireTokenResult {
            &lt;&lt;rw&gt;&gt; +string AccessToken
            &lt;&lt;rw&gt;&gt; +DateTimeOffset ExpiresOn
            &lt;&lt;rw&gt;&gt; +string TenantId
            &lt;&lt;rw&gt;&gt; +string IdToken
            &lt;&lt;rw&gt;&gt; +IEnumerable&lt;string&gt; Scopes
            &lt;&lt;rw&gt;&gt; +Guid CorrelationId
            &lt;&lt;rw&gt;&gt; +string TokenType
            &lt;&lt;rw&gt;&gt; +IReadOnlyDictionary&lt;string, string&gt; AdditionalResponseParameters
            &lt;&lt;rw&gt;&gt; +X509Certificate2 BindingCertificate
    }
    class ITokenAcquirer { <<interface>>
    +Task&lt;AcquireTokenResult&gt; GetTokenForUserAsync(IEnumerable&lt;string&gt; scopes, AcquireTokenOptions tokenAcquisitionOptions, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;AcquireTokenResult&gt; GetTokenForAppAsync(string scope, AcquireTokenOptions tokenAcquisitionOptions, CancellationToken cancellationToken)
    }
    class ITokenAcquirerFactory { <<interface>>
    +ITokenAcquirer GetTokenAcquirer(IdentityApplicationOptions identityApplicationOptions)
    +ITokenAcquirer GetTokenAcquirer(string optionName)
    }
    class ManagedIdentityOptions {
    +ManagedIdentityOptions Clone()
    &lt;&lt;rw&gt;&gt; +string UserAssignedClientId
    }
 }

        namespace DownstreamApis {
    class AuthorizationHeaderProviderOptions {
    +AuthorizationHeaderProviderOptions Clone()
    #AuthorizationHeaderProviderOptions CloneInternal()
    +string GetApiUrl()
            &lt;&lt;rw&gt;&gt; +string BaseUrl
            &lt;&lt;rw&gt;&gt; +string RelativePath
            &lt;&lt;rw&gt;&gt; +string HttpMethod
            &lt;&lt;rw&gt;&gt; +Action&lt;HttpRequestMessage&gt; CustomizeHttpRequestMessage
            &lt;&lt;rw&gt;&gt; +AcquireTokenOptions AcquireTokenOptions
            &lt;&lt;rw&gt;&gt; +string ProtocolScheme
            &lt;&lt;rw&gt;&gt; +bool RequestAppToken
    }
    class DownstreamApiOptions {
    +DownstreamApiOptions Clone()
    #AuthorizationHeaderProviderOptions CloneInternal()
         &lt;&lt;rw&gt;&gt; +IEnumerable&lt;string&gt; Scopes
            &lt;&lt;rw&gt;&gt; +Func&lt;object?,HttpContent?&gt; Serializer
            &lt;&lt;rw&gt;&gt; +Func&lt;HttpContent?,object?&gt; Deserializer
            &lt;&lt;rw&gt;&gt; +string AcceptHeader
            &lt;&lt;rw&gt;&gt; +string ContentType
            &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraQueryParameters
            &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraHeaderParameters
    }
    class DownstreamApiOptionsReadOnlyHttpMethod {
    +DownstreamApiOptionsReadOnlyHttpMethod Clone()
    #AuthorizationHeaderProviderOptions CloneInternal()
    &lt;&lt;ro&gt;&gt; +string HttpMethod
    }

        class IAuthorizationHeaderProvider { <<interface>> }
        class IAuthorizationHeaderProvider_TResult_ { <<interface>> }
        class IBoundAuthorizationHeaderProvider { <<interface>> }
        class IDownstreamApi { <<interface>>
               +CallApiAsync(...)
               +CallApiForUserAsync(...)
               +CallApiForAppAsync(...)
               +Generic overloads() ... }
 }


    IdentityApplicationOptions <|-- MicrosoftEntraApplicationOptions : Inherits
    MicrosoftEntraApplicationOptions <|-- MicrosoftIdentityApplicationOptions : Inherits
    AuthorizationHeaderProviderOptions <|-- DownstreamApiOptions : Inherits
    DownstreamApiOptions <|-- DownstreamApiOptionsReadOnlyHttpMethod : Inherits

    CredentialDescription *-- "SourceType" CredentialSource : Has
    CredentialDescription --> "DecryptKeysAuthenticationOptions" AuthorizationHeaderProviderOptions : Has
    CredentialDescription *-- "CredentialType" CredentialType : Has

    IdentityApplicationOptions --> "ClientCredentials" CredentialDescription : Has many
    IdentityApplicationOptions --> "TokenDecryptionCredentials" CredentialDescription : Has many
    AuthorizationHeaderProviderOptions --> "AcquireTokenOptions" AcquireTokenOptions : Has
    AcquireTokenOptions --> "ManagedIdentity" ManagedIdentityOptions : Has

   ITokenAcquirerFactory --> ITokenAcquirer : produces
   ITokenAcquirer -->  AcquireTokenOptions : parametrized by
   AcquireTokenOptions --> "ManagedIdentity" ManagedIdentityOptions : Has
   ITokenAcquirer -->  AcquireTokenResult : returns
```

Note:
- for `AuthorizationHeaderProviderOptions` "Defaults: ProtocolScheme=Bearer, HttpMethod=Get"
-  for `DownstreamApiOptions` "Defaults: AcceptHeader=application/json, ContentType=application/json
-  for `IdentityApplicationOptions` "Effective audiences = Audience ∪ Audiences"

### Application options and credentials

   The application options are typically the options that you find in configuration files like the appsettings.json
   file. They describe the authentication aspects of your application. The library offers two layer. A standard
   layer, and a Microsoft Identity platform specialization.

  ```mermaid
  classDiagram
   class CredentialDescription {
    &lt;&lt;ro&gt;&gt; +string Id
    &lt;&lt;rw&gt;&gt; +CredentialSource SourceType
    &lt;&lt;rw&gt;&gt; +string KeyVaultUrl
    &lt;&lt;rw&gt;&gt; +string CertificateStorePath
    &lt;&lt;rw&gt;&gt; +string CertificateDistinguishedName
    &lt;&lt;rw&gt;&gt; +string CertificateSubjectName
    &lt;&lt;rw&gt;&gt; +string KeyVaultCertificateName
    &lt;&lt;rw&gt;&gt; +string CertificateThumbprint
    &lt;&lt;rw&gt;&gt; +string CertificateDiskPath
    &lt;&lt;rw&gt;&gt; +string CertificatePassword
    &lt;&lt;rw&gt;&gt; +string Base64EncodedValue
    &lt;&lt;rw&gt;&gt; +string ClientSecret
    &lt;&lt;rw&gt;&gt; +string ManagedIdentityClientId
    &lt;&lt;rw&gt;&gt; +string SignedAssertionFileDiskPath
    &lt;&lt;rw&gt;&gt; +AuthorizationHeaderProviderOptions DecryptKeysAuthenticationOptions
    &lt;&lt;rw&gt;&gt; +string TokenExchangeAuthority
    &lt;&lt;rw&gt;&gt; +X509Certificate2 Certificate
    &lt;&lt;rw&gt;&gt; +Object CachedValue
    &lt;&lt;rw&gt;&gt; +bool Skip
    &lt;&lt;rw&gt;&gt; +bool UseBoundCredential
    &lt;&lt;ro&gt;&gt; +CredentialType CredentialType
    &lt;&lt;rw&gt;&gt; +string TokenExchangeUrl
    &lt;&lt;rw&gt;&gt; +string CustomSignedAssertionProviderName
    &lt;&lt;rw&gt;&gt; +Dictionary&lt;string, Object&gt; CustomSignedAssertionProviderData
    &lt;&lt;rw&gt;&gt; +string Algorithm
    }
    class CredentialSource { <<enum>>
    Certificate = 0
    KeyVault = 1
    Base64Encoded = 2
    Path = 3
    StoreWithThumbprint = 4
    StoreWithDistinguishedName = 5
    ClientSecret = 6
    SignedAssertionFromManagedIdentity = 7
    SignedAssertionFilePath = 8
    SignedAssertionFromVault = 9
    AutoDecryptKeys = 10
    CustomSignedAssertion = 11
    ManagedCertificate = 12
    StoreWithSubjectName = 13
    }
    class CredentialType { <<enum>>
    Certificate = 0
    Secret = 1
    SignedAssertion = 2
    DecryptKeys = 3
    }
    class IdentityApplicationOptions {
    &lt;&lt;rw&gt;&gt; +string Authority
    &lt;&lt;rw&gt;&gt; +string ClientId
    &lt;&lt;rw&gt;&gt; +bool EnablePiiLogging
    &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraQueryParameters
    &lt;&lt;rw&gt;&gt; +IEnumerable&lt;CredentialDescription&gt; ClientCredentials
    &lt;&lt;rw&gt;&gt; +string Audience
    &lt;&lt;rw&gt;&gt; +IEnumerable&lt;string&gt; Audiences
    &lt;&lt;rw&gt;&gt; +IEnumerable&lt;CredentialDescription&gt; TokenDecryptionCredentials
    &lt;&lt;rw&gt;&gt; +bool AllowWebApiToBeAuthorizedByACL
    }
    class MicrosoftEntraApplicationOptions {
    &lt;&lt;rw&gt;&gt; +string Name
    &lt;&lt;rw&gt;&gt; +string Instance
    &lt;&lt;rw&gt;&gt; +string TenantId
    &lt;&lt;rw&gt;&gt; +string Authority
    &lt;&lt;rw&gt;&gt; +string AppHomeTenantId
    &lt;&lt;rw&gt;&gt; +string AzureRegion
    &lt;&lt;rw&gt;&gt; +IEnumerable&lt;string&gt; ClientCapabilities
    &lt;&lt;rw&gt;&gt; +bool SendX5C
    }
    class MicrosoftIdentityApplicationOptions {
    &lt;&lt;rw&gt;&gt; +bool WithSpaAuthCode
    &lt;&lt;rw&gt;&gt; +string Domain
    &lt;&lt;rw&gt;&gt; +string EditProfilePolicyId
    &lt;&lt;rw&gt;&gt; +string SignUpSignInPolicyId
    &lt;&lt;rw&gt;&gt; +string ResetPasswordPolicyId
    &lt;&lt;ro&gt;&gt; +string DefaultUserFlow
    &lt;&lt;rw&gt;&gt; +string ResetPasswordPath
    &lt;&lt;rw&gt;&gt; +string ErrorPath
    }

    IdentityApplicationOptions <|-- MicrosoftEntraApplicationOptions : Inherits
    MicrosoftEntraApplicationOptions <|-- MicrosoftIdentityApplicationOptions : Inherits

    CredentialDescription *-- "SourceType" CredentialSource : Has
    CredentialDescription --> "DecryptKeysAuthenticationOptions" AuthorizationHeaderProviderOptions : Has
    note for AuthorizationHeaderProviderOptions "see below"
    CredentialDescription *-- "CredentialType" CredentialType : Has
    IdentityApplicationOptions --> "ClientCredentials" CredentialDescription : Has many
    IdentityApplicationOptions --> "TokenDecryptionCredentials" CredentialDescription : Has many

   ```

For details about Credentials, see [CredentialDecription](./docs/credentialdescription.md)

### Credential loaders
   An important part of the application options are the credentials. In addition to the credential descriptions, the
   library offers extensibility mechanisms so that implementers can add their own credential source loaders.

   ```mermaid
   classDiagram
   class CredentialSourceLoaderParameters {
    &lt;&lt;rw&gt;&gt; +string ClientId
    &lt;&lt;rw&gt;&gt; +string Authority
    }
    class ICredentialsLoader { <<interface>>
    +Task LoadCredentialsIfNeededAsync(CredentialDescription credentialDescription, CredentialSourceLoaderParameters parameters)
    +Task&lt;CredentialDescription&gt; LoadFirstValidCredentialsAsync(IEnumerable&lt;CredentialDescription&gt; credentialDescriptions, CredentialSourceLoaderParameters parameters)
    +Void ResetCredentials(IEnumerable&lt;CredentialDescription&gt; credentialDescriptions)
    &lt;&lt;ro&gt;&gt; +IDictionary&lt;CredentialSource, ICredentialSourceLoader&gt; CredentialSourceLoaders
    }
    class ICredentialSourceLoader { <<interface>>
    +Task LoadIfNeededAsync(CredentialDescription credentialDescription, CredentialSourceLoaderParameters parameters)
    &lt;&lt;ro&gt;&gt; +CredentialSource CredentialSource
    }
    class ICustomSignedAssertionProvider { <<interface>>
    &lt;&lt;ro&gt;&gt; +string Name
    }

    ICredentialSourceLoader <|-- ICustomSignedAssertionProvider : Inherits
    ICredentialSourceLoader *-- "CredentialSource" CredentialSource : Has
    ICredentialsLoader --> ICredentialSourceLoader : Loads
    ICredentialSourceLoader --> CredentialSourceLoaderParameters : Uses
    note for CredentialSource "see above"
   ```

   There can be several application options with different names (for instance in ASP.NET Core these would be different
   authentication schemes)

### Token acquisition

Once configured, an application can acquire tokens from the Identity provider. This is a low level API, in the sense that
you would probably prefer to call downstream web APIs without having to be preoccupied about the authentication aspects. If you
really want to use the lower level API, you should:
- get hold of a ITokenAcquirerFactory. Implementations can provide a TokenAcquirerFactory for instance, with a singleton.
- get a ITokenAcquirer (by its name, for instance). This corresponds to the application options
- From the token acquirer get a token for on behalf of the user, or the app. If you don't specify any AcquireTokenOptions,
  the implementation should do its best effort. The AcquireTokenOptions enable you to override the defaults.

For direct managed identity acquisition, `RequestOverMtls` requests a bearer token over mutual TLS
without binding the returned token to the certificate. It defaults to `false`. To request an mTLS
proof-of-possession token instead, set `ProtocolScheme` to `MTLS_POP` on the authorization header or
downstream API options and omit `RequestOverMtls`.

`MinimumTokenBindingStrength` specifies a minimum for managed identity `MTLS_POP`, not a choice of
a particular key. It does not enable PoP or apply to bearer tokens, including those acquired over
mTLS. Both properties have no explicit initializers: an unset `RequestOverMtls` is `false`, and an
unset `MinimumTokenBindingStrength` is `None`. There is no imposed isolation or attestation requirement.

The public `MtlsBindingStrength` enum describes platform-neutral minimum guarantees:

| Strength | Value | Requirement |
|---|---|---|
| `None` | `0` | No minimum; does not disable PoP or attestation. |
| `Software` | `1` | At least software-backed binding; hardware isolation and attestation are not required. |
| `KeyIsolation` | `3` | Hardware-backed key isolation; attestation is not required. |
| `AttestedKeyIsolation` | `4` | Hardware-backed key isolation with verified key attestation. |

Value `2` is reserved. A lower minimum permits stronger binding: `Software` does not force a
host capable of isolated keys to use a software key. `KeyIsolation` permits an attested key;
it does not disable attestation. For an explicit `AttestedKeyIsolation` requirement, implementations
must require both isolation capability and attestation support, and fail if either is unavailable
or attestation fails. An unmet minimum must not fall back to weaker binding or a bearer token.
There is no separate per-request attestation-disable switch. Backend names alone do not establish
that a minimum is met.

These values are not interchangeable with MSAL's enum values. Implementations must map guarantees
explicitly and reject requirements they cannot satisfy, rather than cast between enums. In
particular, MSAL's existing `KeyGuard = 3` tier corresponds to the attested requirement represented
here by `AttestedKeyIsolation = 4`, not to this contract's `KeyIsolation = 3`. This revises the
unshipped draft's meaning of value `3`; consumers of that draft must update their configuration
and mappings.

Implementations must reject combining `RequestOverMtls` with `MTLS_POP`, and reject non-`None`
minimum strengths outside direct managed identity `MTLS_POP`. These are shared contracts; runtime
validation, strength enforcement, attestation integration, and cache isolation belong to the token
acquisition implementation. This contract does not extend strength controls to federated identity
credentials, certificate-based confidential clients, or user-token flows.

The following downstream API options request a bearer token over mTLS. Set `UserAssignedClientId`
to a client ID for a user-assigned identity; the empty value selects a system-assigned identity.

```json
{
  "ProtocolScheme": "Bearer",
  "RequestAppToken": true,
  "AcquireTokenOptions": {
    "ManagedIdentity": { "UserAssignedClientId": "" },
    "RequestOverMtls": true
  }
}
```

To request a PoP token with an explicit attested key-isolation minimum:

```json
{
  "ProtocolScheme": "MTLS_POP",
  "RequestAppToken": true,
  "AcquireTokenOptions": {
    "ManagedIdentity": { "UserAssignedClientId": "" },
    "MinimumTokenBindingStrength": "AttestedKeyIsolation"
  }
}
```

The equivalent C# options are:

```csharp
var options = new DownstreamApiOptions
{
    ProtocolScheme = "MTLS_POP",
    RequestAppToken = true,
    AcquireTokenOptions = new AcquireTokenOptions
    {
        ManagedIdentity = new ManagedIdentityOptions(),
        MinimumTokenBindingStrength = MtlsBindingStrength.AttestedKeyIsolation
    }
};
```

| Token | `ProtocolScheme` | `RequestOverMtls` | `MinimumTokenBindingStrength` |
|---|---|---|---|
| Ordinary bearer | `Bearer` | Omit | Omit |
| Bearer over mTLS | `Bearer` | `true` | Omit |
| mTLS PoP, no minimum | `MTLS_POP` | Omit | Omit or `None` |
| mTLS PoP, software minimum | `MTLS_POP` | Omit | `Software` |
| mTLS PoP, isolated-key minimum | `MTLS_POP` | Omit | `KeyIsolation` |
| mTLS PoP, attested isolated-key minimum | `MTLS_POP` | Omit | `AttestedKeyIsolation` |

```mermaid
classDiagram
   class AcquireTokenOptions {
    +AcquireTokenOptions Clone()
    &lt;&lt;rw&gt;&gt; +string AuthenticationOptionsName
    &lt;&lt;rw&gt;&gt; +Nullable&lt;Guid&gt; CorrelationId
    &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraQueryParameters
    &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, Object&gt; ExtraParameters
    &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraHeaderParameters
    &lt;&lt;rw&gt;&gt; +string Claims
    &lt;&lt;rw&gt;&gt; +string ClaimsFromClient
    &lt;&lt;rw&gt;&gt; +string FmiPath
    &lt;&lt;rw&gt;&gt; +bool ForceRefresh
    &lt;&lt;rw&gt;&gt; +string PopPublicKey
    &lt;&lt;rw&gt;&gt; +string PopClaim
    &lt;&lt;rw&gt;&gt; +ManagedIdentityOptions ManagedIdentity
    &lt;&lt;rw&gt;&gt; +bool RequestOverMtls
    &lt;&lt;rw&gt;&gt; +MtlsBindingStrength MinimumTokenBindingStrength
    &lt;&lt;rw&gt;&gt; +string LongRunningWebApiSessionKey
    &lt;&lt;ro&gt;&gt; +string LongRunningWebApiSessionKeyAuto
    &lt;&lt;rw&gt;&gt; +string Tenant
    &lt;&lt;rw&gt;&gt; +string UserFlow
    }
    class MtlsBindingStrength {
    <<enumeration>>
    None = 0
    Software = 1
    KeyIsolation = 3
    AttestedKeyIsolation = 4
    }
    class AcquireTokenResult {
    &lt;&lt;rw&gt;&gt; +string AccessToken
    &lt;&lt;rw&gt;&gt; +DateTimeOffset ExpiresOn
    &lt;&lt;rw&gt;&gt; +string TenantId
    &lt;&lt;rw&gt;&gt; +string IdToken
    &lt;&lt;rw&gt;&gt; +IEnumerable&lt;string&gt; Scopes
    &lt;&lt;rw&gt;&gt; +Guid CorrelationId
    &lt;&lt;rw&gt;&gt; +string TokenType
    &lt;&lt;rw&gt;&gt; +IReadOnlyDictionary&lt;string, string&gt; AdditionalResponseParameters
    &lt;&lt;rw&gt;&gt; +X509Certificate2 BindingCertificate
    }
    class ITokenAcquirer { <<interface>>
    +Task&lt;AcquireTokenResult&gt; GetTokenForUserAsync(IEnumerable&lt;string&gt; scopes, AcquireTokenOptions tokenAcquisitionOptions, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;AcquireTokenResult&gt; GetTokenForAppAsync(string scope, AcquireTokenOptions tokenAcquisitionOptions, CancellationToken cancellationToken)
    }
    class ITokenAcquirerFactory { <<interface>>
    +ITokenAcquirer GetTokenAcquirer(IdentityApplicationOptions identityApplicationOptions)
    +ITokenAcquirer GetTokenAcquirer(string optionName)
    }
    class ManagedIdentityOptions {
    +ManagedIdentityOptions Clone()
    &lt;&lt;rw&gt;&gt; +string UserAssignedClientId
    }

   ITokenAcquirerFactory ..> ITokenAcquirer : produces
   ITokenAcquirer -->  AcquireTokenOptions : parametrized by
   AcquireTokenOptions --> "ManagedIdentity" ManagedIdentityOptions : Has
   ITokenAcquirer ..>  AcquireTokenResult : returns
```

## Call downstream APIs

It's also possible (and recommended) to use higher level APIs:
- IDownstreamApi enables you to call a downstream web API and let the implementation handle the serialization of the
  input parameter (if any), handling the getting the authorization header and attaching it to the HttpClient, call
  the downstream web API, handle errors, deserialize the answer and return it as a strongly typed object. You can
  use customize all these steps, for instance by providing your own serializer / deserializer.
- IAuthorizationHeaderProvider is the component that provides the authorization header, delegating to the ITokenAcquirer.
  Whereas ITokenAcquirer only knows about tokens, IAuthorizationHeaderProvider knows about protocols (for instance bearer,
  Pop, etc ...)
- IBoundAuthorizationHeaderProvider returns authorization headers along with bound certificate information, useful for
  scenarios requiring certificate binding details.

 ```mermaid
 classDiagram
    class AuthorizationHeaderProviderOptions {
    +AuthorizationHeaderProviderOptions Clone()
    #AuthorizationHeaderProviderOptions CloneInternal()
    +string GetApiUrl()
    &lt;&lt;rw&gt;&gt; +string BaseUrl
    &lt;&lt;rw&gt;&gt; +string RelativePath
    &lt;&lt;rw&gt;&gt; +string HttpMethod
    &lt;&lt;rw&gt;&gt; +Action&lt;HttpRequestMessage&gt; CustomizeHttpRequestMessage
    &lt;&lt;rw&gt;&gt; +AcquireTokenOptions AcquireTokenOptions
    &lt;&lt;rw&gt;&gt; +string ProtocolScheme
    &lt;&lt;rw&gt;&gt; +bool RequestAppToken
    }
    class DownstreamApiOptions {
    +DownstreamApiOptions Clone()
    #AuthorizationHeaderProviderOptions CloneInternal()
    &lt;&lt;rw&gt;&gt; +IEnumerable&lt;string&gt; Scopes
    &lt;&lt;rw&gt;&gt; +Func&lt;Object, HttpContent&gt; Serializer
    &lt;&lt;rw&gt;&gt; +Func&lt;HttpContent, Object&gt; Deserializer
    &lt;&lt;rw&gt;&gt; +string AcceptHeader
    &lt;&lt;rw&gt;&gt; +string ContentType
    &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraQueryParameters
    &lt;&lt;rw&gt;&gt; +IDictionary&lt;string, string&gt; ExtraHeaderParameters
    }
    class DownstreamApiOptionsReadOnlyHttpMethod {
    +DownstreamApiOptionsReadOnlyHttpMethod Clone()
    #AuthorizationHeaderProviderOptions CloneInternal()
    &lt;&lt;ro&gt;&gt; +string HttpMethod
    }
    class IAuthorizationHeaderProvider { <<interface>>
    +Task&lt;string&gt; CreateAuthorizationHeaderForUserAsync(IEnumerable&lt;string&gt; scopes, AuthorizationHeaderProviderOptions authorizationHeaderProviderOptions, ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken)
    +Task&lt;string&gt; CreateAuthorizationHeaderForAppAsync(string scopes, AuthorizationHeaderProviderOptions downstreamApiOptions, CancellationToken cancellationToken)
    +Task&lt;string&gt; CreateAuthorizationHeaderAsync(IEnumerable&lt;string&gt; scopes, AuthorizationHeaderProviderOptions options, ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken)
    }
    class IBoundAuthorizationHeaderProvider { <<interface>>
    +Task&lt;OperationResult&lt;AuthorizationHeaderInformation, AuthorizationHeaderError&gt;&gt; CreateBoundAuthorizationHeaderAsync(DownstreamApiOptions downstreamApiOptions, ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken)
    }
    class IDownstreamApi { <<interface>>
    +Task&lt;HttpResponseMessage&gt; CallApiAsync(DownstreamApiOptions downstreamApiOptions, ClaimsPrincipal user, HttpContent content, CancellationToken cancellationToken)
    +Task&lt;HttpResponseMessage&gt; CallApiAsync(string serviceName, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, HttpContent content, CancellationToken cancellationToken)
    +Task&lt;HttpResponseMessage&gt; CallApiForUserAsync(string serviceName, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, HttpContent content, CancellationToken cancellationToken)
    +Task&lt;HttpResponseMessage&gt; CallApiForAppAsync(string serviceName, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, HttpContent content, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; CallApiForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; CallApiForUserAsync(string serviceName, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; CallApiForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; CallApiForAppAsync(string serviceName, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; CallApiForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; CallApiForUserAsync(string serviceName, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; CallApiForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; CallApiForAppAsync(string serviceName, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptions&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; GetForUserAsync(string serviceName, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; GetForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; GetForAppAsync(string serviceName, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; GetForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task PostForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PostForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task PostForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PostForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task PutForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PutForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task PutForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PutForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task PatchForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PatchForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task PatchForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PatchForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task DeleteForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; DeleteForUserAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task DeleteForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; DeleteForAppAsync(string serviceName, IDownstreamApi.TInput input, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; GetForUserAsync(string serviceName, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; GetForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; GetForAppAsync(string serviceName, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; GetForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task PostForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PostForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task PostForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PostForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task PutForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PutForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task PutForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PutForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task PatchForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PatchForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task PatchForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; PatchForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task DeleteForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; DeleteForUserAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, ClaimsPrincipal user, CancellationToken cancellationToken)
    +Task DeleteForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    +Task&lt;IDownstreamApi.TOutput&gt; DeleteForAppAsync(string serviceName, IDownstreamApi.TInput input, JsonTypeInfo&lt;IDownstreamApi.TInput&gt; inputJsonTypeInfo, JsonTypeInfo&lt;IDownstreamApi.TOutput&gt; outputJsonTypeInfo, Action&lt;DownstreamApiOptionsReadOnlyHttpMethod&gt; downstreamApiOptionsOverride, CancellationToken cancellationToken)
    }

    AuthorizationHeaderProviderOptions <|-- DownstreamApiOptions : Inherits
    DownstreamApiOptions <|-- DownstreamApiOptionsReadOnlyHttpMethod : Inherits
    IAuthorizationHeaderProvider <|-- IAuthorizationHeaderProvider2 : Inherits
    CredentialDescription --> "DecryptKeysAuthenticationOptions" AuthorizationHeaderProviderOptions : Has
    AuthorizationHeaderProviderOptions --> "AcquireTokenOptions" AcquireTokenOptions : Has
    AcquireTokenOptions --> "ManagedIdentity" ManagedIdentityOptions : Has
    IDownstreamApi ..> DownstreamApiOptions : Uses
    IAuthorizationHeaderProvider ..> AuthorizationHeaderProviderOptions : Uses
    IAuthorizationHeaderProvider2 ..> AuthorizationHeaderProviderOptions : Uses

```


### Extensibility
Credential loading extensibility points.

```mermaid
classDiagram
    class CredentialSourceLoaderParameters {
        +string ClientId
        +string Authority
    }
    class ICredentialSourceLoader { <<interface>>
        +Task LoadIfNeededAsync(CredentialDescription, CredentialSourceLoaderParameters?)
        +CredentialSource CredentialSource
    }
    class ICustomSignedAssertionProvider { <<interface>>
        +string Name
    }
    class ICredentialsLoader { <<interface>>
        +IDictionary&lt;CredentialSource, ICredentialSourceLoader&gt; CredentialSourceLoaders
        +Task LoadCredentialsIfNeededAsync(CredentialDescription, CredentialSourceLoaderParameters?)
        +Task &lt;CredentialDescription?&gt; LoadFirstValidCredentialsAsync(IEnumerable&lt;CredentialDescription&gt;, CredentialSourceLoaderParameters?)
        +void ResetCredentials(IEnumerable<CredentialDescription>)
    }
    ICredentialSourceLoader <|-- ICustomSignedAssertionProvider : Inherits
    ICredentialsLoader --> ICredentialSourceLoader : Uses
    ICredentialSourceLoader --> CredentialSourceLoaderParameters : Uses
```

## Contributing

This project welcomes contributions and suggestions.  Most contributions require you to agree to a
Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us
the rights to use your contribution. For details, visit https://cla.opensource.microsoft.com.

When you submit a pull request, a CLA bot will automatically determine whether you need to provide
a CLA and decorate the PR appropriately (e.g., status check, comment). Simply follow the instructions
provided by the bot. You will only need to do this once across all repos using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/).
For more information see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or
contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any additional questions or comments.

## Trademarks

This project may contain trademarks or logos for projects, products, or services. Authorized use of Microsoft
trademarks or logos is subject to and must follow
[Microsoft's Trademark & Brand Guidelines](https://www.microsoft.com/en-us/legal/intellectualproperty/trademarks/usage/general).
Use of Microsoft trademarks or logos in modified versions of this project must not cause confusion or imply Microsoft sponsorship.
Any use of third-party trademarks or logos are subject to those third-party's policies.
