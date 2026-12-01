// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Microsoft.Identity.Abstractions;

/// <summary>
/// Specifies the minimum binding strength for managed identity mTLS proof-of-possession.
/// </summary>
/// <remarks>
/// Specifies whether verified key attestation is required.
/// A minimum permits stronger binding; it does not select a particular key or disable attestation.
/// Implementations must explicitly map these requirements to their provider's capabilities,
/// rather than cast numeric values between provider and abstraction enums.
/// </remarks>
public enum MtlsBindingStrength
{
    /// <summary>
    /// Does not require key attestation. Does not disable proof-of-possession or prevent attested binding.
    /// </summary>
    unattested = 0,

    /// <summary>
    /// Requires binding to a key with verified key attestation.
    /// Token acquisition must fail if attestation support is unavailable,
    /// or attestation fails, rather than fall back to weaker binding or a bearer token.
    /// </summary>
    attested = 1,
}
