// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Microsoft.Identity.Abstractions;

/// <summary>
/// Specifies the minimum binding strength for managed identity mTLS proof-of-possession.
/// </summary>
/// <remarks>
/// Higher values require stronger protection. The value 2 is reserved.
/// A minimum permits stronger binding; it does not select a particular key or disable attestation.
/// Implementations must explicitly map these requirements to their provider's capabilities,
/// rather than cast numeric values between provider and abstraction enums.
/// </remarks>
public enum MtlsBindingStrength
{
    /// <summary>
    /// Imposes no minimum binding strength. Does not disable proof-of-possession or attestation.
    /// </summary>
    None = 0,

    /// <summary>
    /// Requires at least software-backed binding. Hardware isolation and attestation are not required.
    /// </summary>
    Software = 1,

    /// <summary>
    /// Requires binding to a key protected by hardware-backed isolation. Attestation is not required,
    /// but an attested isolated key also satisfies this minimum.
    /// Token acquisition must fail if the required isolation is unavailable.
    /// </summary>
    KeyIsolation = 3,

    /// <summary>
    /// Requires binding to a key protected by hardware-backed isolation with verified key attestation.
    /// Token acquisition must fail if the required isolation or attestation support is unavailable,
    /// or attestation fails, rather than fall back to weaker binding or a bearer token.
    /// </summary>
    AttestedKeyIsolation = 4,
}
