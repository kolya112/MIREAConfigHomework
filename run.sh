#!/bin/sh
root=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
exec dotnet "$root/src/MIREAConfigHomework/bin/Release/net10.0/MIREAConfigHomework.dll"
