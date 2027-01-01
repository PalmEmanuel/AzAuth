# Changelog for the module

The format is based on and uses the types of changes according to [Keep a Changelog](https://keepachangelog.com/en/1.0.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.12.0] - 2027-01-01

### Fixed

- Fixed Device Code flow issue when authenticating multiple times

### Changed

- Bumped Microsoft.VisualStudio.Threading from 18.12.1 to 18.13.4
- Bumped System.IdentityModel.Tokens.Jwt from 8.22.0 to 8.26.0
- Bumped System.Security.Cryptography.ProtectedData from 10.0.13 to 11.0.1
- Bumped Microsoft.Identity.Client.NativeInterop from 0.20.6 to 0.20.8

## [2.11.0] - 2026-10-16

### Fixed

- Non-interactive authentication now properly uses previous interactive authentication as first option

### Changed

- Bumped System.Security.Cryptography.ProtectedData from 10.0.10 to 10.0.13
- Bumped Microsoft.VisualStudio.Threading from 18.7.23 to 18.12.1

## [2.10.0] - 2026-08-05

### Changed

- Bumped Azure.Identity from 1.19.0 to 1.21.0
- Bumped Azure.Identity.Broker from 1.4.0 to 1.7.0
- Bumped Microsoft.VisualStudio.Threading from 17.14.15 to 18.7.23
- Bumped System.IdentityModel.Tokens.Jwt from 8.17.0 to 8.22.0
- Bumped System.Security.Cryptography.ProtectedData from 10.0.5 to 10.0.10
- Bumped Microsoft.Identity.Client.NativeInterop from 0.20.4 to 0.20.6
- Updated build config for Sampler
- Adjusted test for Pester v6 compatibility

## [2.9.0] - 2026-03-30

### Added

- Added `AzureDeveloperCli` to the `CredentialPrecedence` parameter for non-interactive authentication, allowing use of Azure Developer CLI (`azd`) credentials
- Added `-AzurePipelines` parameter set for Azure Pipelines service connection OIDC authentication (`AzurePipelinesCredential`)

### Removed

- Removed deprecated `SharedTokenCache` from the `CredentialPrecedence` parameter and default credential chain, as `SharedTokenCacheCredential` is deprecated in Azure.Identity

## [2.8.0] - 2026-03-05

- Improve error handling by replacing exceptions with WriteError

## [2.7.1] - 2026-03-03

### Changed

- Parameter -Username no longer mandatory for caches with a single account. Get-AzToken will find and try to get a token from the cache if there is only one account in it, which will often allow for a simplified syntax.
  - Get-AzToken -TokenCache 'mycache'
- Parameter -TokenCache is now position 0 in cache commands to allow usage without specifying it
  - Get-AzTokenCache 'mycache'
  - Clear-AzTokenCache 'mycache'
- Improved error handling around caches with better messages and -ErrorAction support
- Bumped System.Security.Cryptography.ProtectedData from 10.0.2 to 10.0.3
- Bumped System.IdentityModel.Tokens.Jwt from 8.15.0 to 8.16.0
- Bumped Azure.Identity from 1.17.0 to 1.18.0
- Bumped Azure.Identity.Broker from 1.3.0 to 1.4.0
- Bumped Microsoft.Identity.Client.NativeInterop from 0.19.4 to 0.20.2

## [2.7.0] - 2026-02-25

### Added

- Adds -UnprotectedTokenCache parameter to solve caching on platforms without encryption functionality

### Changed

- Bump System.IdentityModel.Tokens.Jwt from 8.14.0 to 8.15.0
- Bump System.Security.Cryptography.ProtectedData from 9.0.9 to 10.0.2

## [2.6.2] - 2025-10-11

### Changed

- Bumped Azure.Identity to 1.17.0
- Bumped Azure.Identity.Broker to 1.3.0
- Bumped System.Security.Cryptography.ProtectedData to 9.0.9

## [2.6.1] - 2025-08-17

### Added

- The name of the token cache being removed is now shown in the warning message when using `Clear-AzTokenCache` with the `-Force` parameter

### Changed

- Bumped Azure.Identity to 1.15.0
- Bumped Azure.Identity.Broker to 1.2.1
- Bumped System.IdentityModel.Tokens.Jwt to 8.14.0
- Bumped System.Security.Cryptography.ProtectedData to 9.0.7
- Bumped Microsoft.Identity.Client.NativeInterop to 0.19.4

## [2.6.0] - 2025-07-04

### Added

- New command `Get-AzTokenCache`, closes #96 
- New parameters for `Clear-AzTokenCache`
  - The new `-Force` parameter will attempt to delete the entire token cache directory instead of only clearing it from tokens. _Use at your own risk_, since it deletes a directory and recursively deletes its files on disk.
  - The new `-RootPath` allows for specifying a custom root directory for token caches. This may show up in other commands in the future.
- All token cache parameters now support argument completers to suggest existing caches in the chosen root directory
- Alias `-Name` added for `TokenCache` parameter for Clear- & Get-commands.

## [2.5.0] - 2025-07-01

### Removed

- Removed Visual Studio Code credential option which has been deprecated

### Changed

- When getting Tokens non-interactively, Managed Identity is now last in the credential chain until #112 is fixed
- Bumped Azure.Identity from 1.12.1 to 1.14.1
- Bumped Microsoft.VisualStudio.Threading from 17.12.19 to 17.14.15
- Bumped Azure.Identity.Broker from 1.1.0 to 1.2.0
- Bumped System.IdentityModel.Tokens.Jwt from 8.3.0 to 8.12.1
- Bumped System.Security.Cryptography.ProtectedData from 9.0.0 to 9.0.6
- Bumped Microsoft.Identity.Client.NativeInterop from 0.17.2 to 0.19.3

## [2.4.1] - 2024-12-18

### Changed

- `-TenantId` parameter is now called `-Tenant`, but `-TenantId` alias is still supported #99

## [2.4.0] - 2024-12-12

### Added

- Added -CredentialPrecedence parameter to allow for setting the precedence of the credentials used for non-interactive authentication #13

### Changed

- Parameter -ClientId now explains usage in a warning message when used with non-interactive parameter set

### Fixed

- Downgraded Azure.Identity until issue <https://github.com/Azure/azure-sdk-for-net/issues/47057> is resolved #112

## [2.3.0] - 2024-08-21

### Fixed

- Upgraded gitversion config in repo to support version 6

### Added

- Adds related links links to blog posts for Get-AzToken and the parameters -WorkloadIdentity & -ExternalToken
- Added `-TimeoutSeconds` parameter for Managed Identity authentication and non-interactive authentication
- Added Managed Identity authentication as first option of non-interactive login

## [2.2.10] - 2024-05-22

### Changed

- Bumped Azure.Identity from 1.10.4 to 1.11.3.
- Bumped System.IdentityModule.Tokens.Jwt from 7.2.0 to 7.5.2.
- Bumped Microsoft.VisualStudio.Threading from 7.8.14 to 7.10.48.

## [2.2.9] - 2024-01-22

### Added

- Added support for ClientCertificate authentication [#16](https://github.com/PalmEmanuel/AzAuth/issues/16)

## [2.2.8] - 2024-01-11

### Added

- Implemented Sampler for the GitHub project [#45](https://github.com/PalmEmanuel/AzAuth/issues/45)
- Bumped System.IdentityModule.Tokens.Jwt from 7.0.3 to 7.2.0

### Changed

- Improved build and test workflow to run on multiple platforms
- Updated LICENSE year

[unreleased]: https://github.com/PalmEmanuel/AzAuth/compare/v2.12.0...HEAD
[2.12.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.11.0...v2.12.0
[2.11.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.10.0...v2.11.0
[2.10.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.9.0...v2.10.0
[2.9.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.7.1...v2.9.0
[2.7.1]: https://github.com/PalmEmanuel/AzAuth/compare/v2.7.0...v2.7.1
[2.7.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.6.2...v2.7.0
[2.6.2]: https://github.com/PalmEmanuel/AzAuth/compare/v2.6.1...v2.6.2
[2.6.1]: https://github.com/PalmEmanuel/AzAuth/compare/v2.6.0...v2.6.1
[2.6.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.5.0...v2.6.0
[2.5.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.4.1...v2.5.0
[2.4.1]: https://github.com/PalmEmanuel/AzAuth/compare/v2.4.0...v2.4.1
[2.4.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.3.0...v2.4.0
[2.3.0]: https://github.com/PalmEmanuel/AzAuth/compare/v2.2.10...v2.3.0
[2.2.10]: https://github.com/PalmEmanuel/AzAuth/compare/v2.2.9...v2.2.10
[2.2.9]: https://github.com/PalmEmanuel/AzAuth/compare/v2.2.8...v2.2.9
[2.2.8]: https://github.com/PalmEmanuel/AzAuth/compare/1371440a317d3b48245636c58caeabea85331e21...v2.2.8
