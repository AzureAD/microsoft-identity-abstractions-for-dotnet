12.9.0
=======

## What's Changed
* Added `TokenAcquisitionMetadata.CertificateThumbprint256` to expose the SHA-256 thumbprint of the certificate used for client authentication. The value is `null` for cache hits, non-certificate authentication, or when the provider cannot identify the certificate. See [#280](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/280) by [@tlupes](https://github.com/tlupes).

12.8.0
=======

## What's Changed
* Cloning or copying token acquisition and downstream API options now preserves configured comparers for `Dictionary`, `SortedDictionary`, and `SortedList` collections while keeping the copied collections independent. See [#275](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/275) by [@iarekk](https://github.com/iarekk).
* Added `AcquireTokenOptions.ClaimsFromClient` as the shared contract for client-originated claims JSON. The value is preserved through cloning and is distinct from a server claims challenge or claims embedded in a signed client assertion. See [#274](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/274) by [@Robbie-Microsoft](https://github.com/Robbie-Microsoft).

12.7.0
=======

## What's Changed
* Added a neutral, dependency-free cross-cloud metadata contract with `ICloudMetadataProvider`, `CloudMetadataKeyNames.FederatedCredentialAudience`, and `InMemoryCloudMetadataProvider`. This enables SDKs to contribute and consume metadata by authority host without depending on each other's concrete types. See [#266](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/266).

12.6.1
=======

## What's Changed
* `Clone()` on `AcquireTokenOptions` and `DownstreamApiOptions` (and their copy constructors) now allocate a new container for each mutable collection (`ExtraParameters`, `ExtraQueryParameters`, `ExtraHeadersParameters`, and the `DownstreamApiOptions` header/query collections) instead of copying the references. This makes cloned options safe to override per request without mutating the original — for example a named-configuration instance shared across concurrent requests. Null collections stay null, so the default path allocates nothing, and there is no public API change. See [#269](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/269).
* Improved `CredentialDescription` ID computation. See [#268](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/268).

12.6.0
=======

## What's Changed
* Added `TokenAcquisitionFailureDetails.ServiceErrorCodes` (`IReadOnlyList<string>?`) exposing the service-side error codes returned during a failed token acquisition, alongside the existing error code, sub-error, status code, correlation id, and claims. Additive and non-breaking. See [#264](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/264).

12.5.0
=======

## What's Changed
* Added `AuthorizationHeaderProviderOptions.OnBeforeAuthHeaderCreation` and `AuthorizationHeaderProviderOptions.OnAfterAuthHeaderCreation`. `OnBeforeAuthHeaderCreation` (`Action<HttpRequestMessage>?`) runs before the authorization header is created — use it to shape the request that a request-binding protocol signs (for example a SignedHttpRequest binding the query, headers, or body via the `q`/`h`/`b` claims), so the signature covers the finalized request. `OnAfterAuthHeaderCreation` runs after the header is set, just before the message is sent; it shares this timing with the existing `CustomizeHttpRequestMessage`, which continues to be invoked for backwards compatibility. Additive and non-breaking. See [#262](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/262).

12.4.0
=======

## What's Changed
* Added `TokenAcquisitionMetadata.ExpiresOn` exposing the access token's absolute expiration on the token-acquisition metadata surface, mirroring `AcquireTokenResult.ExpiresOn`. Additive and non-breaking. See [#259](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/259).

12.3.0
=======

## What's Changed
* Added `IAuthorizationHeaderProvider2` (extends `IAuthorizationHeaderProvider`) with metadata-returning counterparts to the three base header-creation methods: `CreateAuthorizationHeaderInformationForUserAsync`, `CreateAuthorizationHeaderInformationForAppAsync`, and `CreateAuthorizationHeaderInformationAsync`. Each mirrors the inputs of its base method and returns `OperationResult<AuthorizationHeaderInformation, AuthorizationHeaderError>` (header value, binding certificate, and token-acquisition metadata) instead of a bare `string`. Additive and non-breaking — existing string-returning callers are unaffected. See [#257](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/257).

12.2.0
=======

## What's Changed
* Added a token-acquisition metadata and failure-details api surface. `AcquireTokenResult`, `AuthorizationHeaderInformation`, and `AuthorizationHeaderError` now expose `TokenAcquisitionMetadata` (cache level, cache-refresh reason, token source, region details, durations, token endpoint, and refresh-on), and `AuthorizationHeaderError` also exposes `TokenAcquisitionFailureDetails` (error code, sub-error, status code, correlation id, and claims). See [#253](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/253).
* Added `AcquireTokenOptionsExtensions` with `GetHttpRequestMessage`/`SetHttpRequestMessage` so callers can flow an `HttpRequestMessage` through `AcquireTokenOptions` for request-aware authorization header creation. See [#255](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/255).

12.1.0
=======

## What's Changed
* Added UseBoundCredential property to CredentialDescription to opt in to Bearer-over-mTLS authentication on a per-credential basis. Defaults to false, so existing configurations are unaffected. Consumer libraries (Microsoft.Identity.Web) read this property at credential-load time to either present a certificate over mTLS for Certificate-type credentials, or wire a bound-credential bundle (signed assertion + binding certificate) for SignedAssertionFromManagedIdentity-type credentials. See PR #252(https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/252).

12.0.0
=======

## What's Changed
* Revert breaking changes introduced in Abstractions 11.0.0. On .NET 10 target, `CachedValue` and `Certificate` extension methods in `CredentialDescription` were reverted to normal properties. See [#250](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/250).

11.2.0
=======

Properties for mTLS authentication - see [#244](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/244)

11.1.0
=======
## New features
* Added StoreWithSubjectName credential source. See [PR #245](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/245).

11.0.0
=======
## Breaking changes

If you build code with the .NET 10 target framework and get this error:
```txt
error CS9260: Feature 'extensions' is not available in C# 13.0. Please use language version 14.0 or greater.
```
make sure you update the `LangVersion` property in your project to 14 or later.

### AOT/NativeAOT Compatibility for .NET 10+

Made `CredentialDescription` AOT-compatible for .NET 10+ by using C# 14 extension properties. This is a **binary breaking change** (though source compatible) for .NET 10+ targets:
- Removes `Certificate` and `CachedValue` as public properties from `CredentialDescription` when targeting .NET 10+
- Adds extension properties with the same names and signatures for .NET 10+, providing property-style access
- Maintains full source compatibility - no code changes required for consumers provided the .NET 10 code is built with C#14 or later.
- Prevents AOT/NativeAOT configuration binding issues with reference-typed properties
- Keeps existing behavior for older target frameworks (netstandard2.0, netstandard2.1, net462, net8.0, net9.0)

**Technical details:**
- For .NET 10+: `Certificate` and `CachedValue` are implemented as extension properties (not visible to config binders)
- For older TFMs: `Certificate` and `CachedValue` remain as regular public properties
- LangVersion updated to `14` to enable C# 14 extension property syntax
- Internal accessor methods (`GetCertificateInternal`, `SetCertificateInternal`, etc.) support extension properties

This enhancement ensures `CredentialDescription` works seamlessly in AOT/NativeAOT compilation scenarios while maintaining backward compatibility.

## New features
* Make CredentialDescription AOT-compatible via C# 14 extension properties (v11.0.0). See [PR #238](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/238).

## Bug fixes
* Invalidate _cachedId in all property setters that affect Id computation. See [PR #240](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/240).

## Fundamentals
* Add codebase navigation guides and architecture decision records. See [PR #241](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/241).

10.0.0
=======
## Breaking changes
Rename `IAuthorizationHeaderProvider2` to `BoundAuthorizationHeaderProvider`. This interface extends `IAuthorizationHeaderProvider` to  create authorization headers with a token which is optionally bound to a certificate (for mTLS Pop). For details, see [PR #232](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/232)

In practice, it's unlikely that this breaking change affects anybody as the renamed interface was new in 9.6.0, and not yet used to the team's knowledge.

9.6.0
======
## New features

* Added new authorization header provider interface  `IAuthorizationHeaderProvider2` supporting token return with binding certificate, expanding certificate-based authentication scenarios. For details, see [PR #223](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/223) and [PR #228](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/228).
* In the ID property of CredentialDescription, renamed ClientSecret to RedactedClientSecret to be more precise about what this is. For details, see [PR #224](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/224).
* Added "Thumbprint" to the ID property in CredentialDescription, enhancing traceability for credentials. For details, see [PR #212](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/212).

## Improvements and fundamentals

* Updated support to .NET 10 GA, ensuring compatibility and access to latest platform features. For details, see [PR #226](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/226).
* Upgraded GitHub Actions workflows to v5 for both checkout and setup-dotnet, improving CI reliability and consistency. For details, see [PR #222](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/222).
* Synchronized README.md diagrams with the current public API surface to keep documentation up to date. See [PR #220](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/220).
* Fixed tests affected by recent internal changes. See [PR #221](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/221).

9.5.0
======
## New features
* Expand Authorization header to support binding certificate for mTLS scenarios. For Details see [#209](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/209)

## Fundamentals
* Migrate repository agent rules from .clinerules to agents.md. For details, see [#206](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/206)
* Update to .NET 10 RC 1 (10.0.100-rc.1.25451.107) with explicit SDK version.
  - Updated GitHub Actions workflow to use explicit .NET 10 RC 1 SDK version instead of wildcard
  - Updated Azure DevOps pipeline template to use explicit .NET 10 RC 1 SDK version
  - Verified compatibility with .NET 10 RC 1 breaking changes

9.4.0
======
# New features
* Add AdditionalResponseParameters and BindingCertificate to AcquireTokenResult. For details see [PR 203](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/203)
* Add conditional targeting for NET 10. See [PR 202](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/202)
* Add enum value for managed certificate in SourceType. For details, see [PR 204](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/204)

Thanks @tlupes made your first contribution in https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/204

9.3.0
======
### New features

Added a new interface `IAuthenticationSchemeInformationProvider` to get the effective authentication scheme corresponding to an option name, depending on the platform. For details, see [PR #200](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/200)

9.2.0
======
### New features

* **OperationResult and OperationError abstractions:**
  Introduced a new `OperationResult<TResult, TError>` struct and `OperationError` base class. These provide a discriminated union for representing either a result or an error, improving error handling and propagation.
  See implementation in [`src/Microsoft.Identity.Abstractions/Results/OperationResult.cs`](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/blob/main/src/Microsoft.Identity.Abstractions/Results/OperationResult.cs) and [`OperationError.cs`](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/blob/main/src/Microsoft.Identity.Abstractions/Results/OperationError.cs).

* **DownstreamApiOptions extensibility:**
  Added two new properties to `DownstreamApiOptions`:
  - `ExtraHeaderParameters` (`IDictionary<string, string>?`): Set extra headers in HTTP requests to downstream APIs.
  - `ExtraQueryParameters` (`IDictionary<string, string>?`): Set extra query parameters in HTTP requests to downstream APIs.
  This enables more flexible API calls and improved integration scenarios.

### Fundamentals

* **Development guidelines and Copilot integration:**
  - Introduced `.clinerules/abstractions-guidelines.md`, `.clinerules/csharp-guidelines.md`, `.clinerules/ai-guidelines.md`, and `.github/copilot-instructions.md` to formalize and document development, AI assistant, and C# code standards for contributors and tooling.
  - Solution file and README updated to reference these guidelines.

* **Analyzer and dependency updates:**
  - Bumped analyzer versions in `Directory.Build.props` for better static analysis (BannedApiAnalyzers and MicrosoftCodeAnalysisPublicApiAnalyzers updated from 3.3.4 to 4.14.0).

9.1.0
======
## New features
* Add a new generic IAuthorizationHeaderProvider<TResult> to have the possiblity of returning authorization header and metadata or error instead of throwing. For details see [#172](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/172)
* Add Algorithm property to CredentialDescription to describe signing credentials. For details see [#182](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/182)
* Adding serializer for CredentialDescription in .NET 8+. See [#176](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/176)

## Foundamentals
* Add dev container to work in Code Spaces. See PR [#175](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/175)
* Adding a doc about CredentialDescription. See PR [#181](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/181)
* Fixing AoT warnings: part 1 - non breaking. See PR [#187](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/187)
* update Readme.md to explain the support policy for the library and the notion of LTS. See PRs [171](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/171), [183](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/184), , [185](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/185)

9.0.0
======
## New features

- Added a new class named `MicrosoftEntraApplicationOptions` inheriting from `IdentityApplicationOptions` and from which `MicrosoftIdentityApplicationOptions` inherits. Moved the EntraID specific
  properties related to web APIs from `MicrosoftIdentityApplicationOptions` to `MicrosoftEntraApplicationOptions`. `MicrosoftIdentityApplicationOptions` now only contains the
  properties related to web apps and B2C. See [#165](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/165) for details.
- Added a `Name` property in `MicrosoftEntraApplicationOptions` to allow for dynamic discovery of ASP.NET Core authentication schemes / named options. See [#168](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/168) for details.
- Changed the way the ID property is computed in ClientCredentials. All sensitive data is also now replaced by a hash. See [#163](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/163) for details.
- Added XML comments with recommendations on which CredentialSource not to use in production. See [#167](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/167) for details.

8.2.0
======
- To support Federated Managed Identities a new parameter `FmiPath` was added to `AcquireTokenOptions`. See [#161](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/161) for details.

8.1.1
======
**

8.1.0
======
## New features:
- To support certain Federation identity cases, you need to add an additional parameter called `TokenExchangeAuthority`. This parameter is necessary when the issuer (the entity that issues the token) for the token exchange URL is different from the application's issuer. See [#155](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/155) for details.
- Added a new interface `ICustomSignedAssertionProvider` for implementing custom signed assertion providers. This interface includes a `Name` property for configuration-friendly naming. See issue [#153](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/153) for details.
- Added extensibility to the `CredentialDescription` class to support custom signed assertion providers. This includes new properties `CustomSignedAssertionProviderName` and `CustomSignedAssertionProviderData`. See issue [#146](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/146) for details.

8.0.0
========
## Fundamentals:

- Removed the Container and ValueOrReference from the public API of CredentialDescription. They were technical debt used for compatibility
  with Microsoft.Identity.Web 1.x, no longer necessary. See [PR #151](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/151)
  for details.

7.2.1
========
## Bug fix:
- `Id` property in `CredentialDescription` was derived from secret values, primarily affecting logging (information level) of credential attempts in `Microsoft.Identity.Web`, it doesn't affect higher log levels because if the failure occurs, it indicates that a credential description has both a credential source that can fail (e.g., certificate) and the `ClientSecret` property set, which is not a typical scenario. See issue [#147](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/147) for details.

7.2.0
========
## New features:
- Add `AppHomeTenantId` to `MicrosoftIdentityApplicationOptions` to allow multi-tenant applications to specify the `AppHomeTenantId` to be used for client credentials. See PR [#142](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/142) and [Id Web](https://github.com/AzureAD/microsoft-identity-web/issues/3121) for details.

7.1.0
========
## New features:
- Add support for internal Microsoft services for token acquisition extensibility. See issue [#135](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/135) for details.

## Engineering excellence
- Add publicAPI, bannedAPI and Async analyzers. See issue [#136](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/136) for details.
- Fix compiler warnings. See issue [#137](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/137) for details.

7.0.0
========
## Breaking changes:
- Extends the 'IDownstreamApi' interface to include overrides with `JsonTypeInfo<T>` parameters for source generated JSON serialization. See  [PR](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/131) for details.

6.0.0
========
## Breaking changes:
- Updates the 'IAuthorizationHeaderProvider' interface to include a new method 'GetAuthorizationHeaderAsync'. See issue [#130](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/130) for details.

5.3.0
========
## New features:
- Added two new properties `AcceptHeader` and `ContentType` to `DownstreamApiOptions` class. See issue [#123](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/123) for details.

## Bug fix:
- Fix file path for xml comment. See issue [#117](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/117) for details.

5.2.0
========
- Added a `TokenExchangeUrl` to the [CredentialDescription](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/blob/main/src/Microsoft.Identity.Abstractions/ApplicationOptions/CredentialDescription.cs#L480) class.

5.1.0
========
## API additions to enable support for managed identities.
- Created a new [ManagedIdentityOptions class](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/blob/main/src/Microsoft.Identity.Abstractions/TokenAcquisition/ManagedIdentityOptions.cs).
- Added a 'ManagedIdentity' property to the [AcquireTokenOptions class](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/blob/main/src/Microsoft.Identity.Abstractions/TokenAcquisition/AcquireTokenOptions.cs). See [#115](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/115) for details.

5.0.0
========
- Introduce a unique identifier for a CredentialDescription object. See [PR](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/94) for details.

- Change `AuthorizationHeaderProviderOptions` to use a `string` instead of `HttpMethod`. See [PR](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/99) for details. This is a breaking change, but shouldn't affect you if you are using the configuration.

- Add integrated API compatibility. See [PR](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/99) for details.


4.1.0
========
- New `Id` property on CredentialDescription. See [PR](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/94) for details

4.0.0
========
- Use Assembly Reference instead of PackageReference. See [PR](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/91) for details.

3.2.1
========
- Improve the XML documentation (See [#85](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/85) and [#86](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/86))
- Add unit tests for a 100% code coverage

3.2.0
========
- Add `RequiresUnreferencedCode` attribute to `IDownstreamApi` and `IDownstreamApiHttpMethods`. See [#82](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/82) for details.

3.1.0
========
- Add `ExtraQueryParameters` to `AcquireTokenOptions`. See [pr](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/79) for details.

3.0.1
========
- Re-add support for net462.

3.0.0
========
- Rename `JwtClaim` to `PopClaim` in `AcquireTokenOptions`. See issue [#74](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/74) for details.
- Remove support for net462.

2.1.0
========
- Support a credential description for auto decrypt keys. See issue [#65](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/65) for details.
- Add `JwtClaim` to `AquireTokenOptions`. See issue [#67]([Support a credential description for auto decrypt keys](https://github.com/AzureAD)/microsoft-identity-abstractions-for-dotnet/issues/67) for details.

2.0.1
========
- Rename `CallAsync` to `CallApiAsync`

2.0.0
========
- Rename DownstreamRestApi to DownstreamApi.

1.2.0
========
- Fixes [54](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/54)

1.1.0
========
- Releasing non-preview version

1.0.6-preview
========
- [#48](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/48)
- [#45](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/45)

1.0.5-preview
========
## API Changes to improve the developer experience
- New property `TokenType` on AcquireTokenResult.
- ApplicationAuthenticationOptions renamed to IdentityApplicationOptions, and MicrosoftAuthenticationOptions to MicrosoftIdentityApplicationOptions
- Removed ITokenAcquirerFactory.GetTokenAcquirer(string authority, string clientId, System.Collections.Generic.IEnumerable<CredentialDescription> clientCredentials, string? region), as the same is doable with GetTokenAcquirer(IdentityApplicationOptions identityApplicationOptions)
- Added helpers to IDownstreamRestApi for each of the Http methods.
- Split DownstreamRestApiOptions into AuthorizationHeaderProviderOptions (now used in IAuthorizationHeaderProvider), and DownstreamRestApiOptions, which adds the scopes. A new derived class DownstreamRestApiOptionsReadOnlyHttpMethod enables a better developer experience in the IDownstreamWebApi methods which names starts with an HttpMethod (no confusion and risk to change the HTTP method in the delegate)

1.0.4-preview
========
## Feature
- Adding extensibility for credentials: see [#30](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/pull/30/files)

1.0.3-preview
==========
## Bug fix:
- Remove param from Interface.

1.0.0-preview
==========
## Bug fix:
- CorrelationId should be a string and not a GUID. See [issue](https://github.com/AzureAD/microsoft-identity-abstractions-for-dotnet/issues/20) for details.
- Rename `AuthenticationOptions` to `ApplicationAuthenticationOptions`.

2.0.2-preview
==========
## Bug fix:
- Remove the default region.

2.0.0
==========
Initial release of Microsoft.Identity.Abstractions which brings interfaces and POCO classes used in all the Microsoft .NET authentication libraries provided by Identity and Network Access (IDNA) see ReadME.md for details.



