# SpearShield

A Windows desktop application that automatically replaces player nametags in Minecraft Java Edition gameplay recordings.

## Version

**0.1.0 Draft**

## Overview

SpearShield anonymizes player identities in recorded Minecraft gameplay by:

- Loading MP4 recordings
- Detecting visible Minecraft nametags
- Tracking nametags across frames
- Removing original nametags
- Rendering replacement text
- Exporting edited videos

## System Requirements

- Windows 10 or Windows 11
- 64-bit only
- .NET 8.0 Runtime

## Supported Formats

**Input:** MP4 (H.264 codec)

**Output:** MP4 (H.264 codec, AAC audio)

## Development

This project uses:

- **.NET 8** (C#)
- **Avalonia UI** (cross-platform desktop framework)
- **Microsoft.Extensions.DependencyInjection** (IoC container)
- **Microsoft.Extensions.Configuration** (settings management)
- **Microsoft.Extensions.Logging** (logging infrastructure)

## Building

```bash
dotnet build SpearShield.sln
```

## Running Tests

```bash
dotnet test SpearShield.sln
```

## Project Structure

```
spearshield/
├── src/
│   ├── SpearShield.App/        Main WPF/Avalonia application
│   ├── SpearShield.Core/       Core business logic
│   ├── SpearShield.Common/     Shared utilities and interfaces
│   ├── SpearShield.Video/      Video file handling
│   ├── SpearShield.Detection/  Nametag detection
│   ├── SpearShield.Tracking/   Frame tracking
│   ├── SpearShield.Rendering/  Text rendering
│   └── SpearShield.QA/         Quality assurance utilities
├── tests/
│   └── SpearShield.Tests/      Unit tests
└── DEVELOPMENT_RULES.md        Development standards
```

## Documentation

- [MASTER_SPECIFICATION](/MASTER_SPECIFICATION/) - Product requirements
- [DEVELOPMENT_RULES.md](/DEVELOPMENT_RULES.md) - Development standards
- [AI_REVIEW_CHECKLIST.md](/AI_REVIEW_CHECKLIST.md) - Milestone validation

## License

See LICENSE file.
