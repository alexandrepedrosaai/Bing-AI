#!/usr/bin/env bash
set -euo pipefail
dotnet test tests/Fusion.Contracts.Tests/Fusion.Contracts.Tests.csproj -c Release
