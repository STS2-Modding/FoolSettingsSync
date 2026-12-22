# Unit tests of this patch: the simulated players (if any) and compatibility with the installed game and MODs.
# Nothing is installed or changed in the game. The game folder comes from STS2_PATH (or STS2_GAME).
$ErrorActionPreference = 'Stop'
dotnet run --project (Join-Path $PSScriptRoot '..\tests\Tests') -c Release
exit $LASTEXITCODE
