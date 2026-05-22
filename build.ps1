param(
  [string]$Configuration = "Debug"
)

$ErrorActionPreference = "Stop"

dotnet build SjcEBooking.sln -c $Configuration -m:1 -p:RestoreUseStaticGraphEvaluation=true
