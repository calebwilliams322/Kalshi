#!/bin/bash
export PATH="/opt/homebrew/bin:$PATH"
cd "$(dirname "$0")/src/SportsOptions.Pipeline"
exec dotnet run
