#!/bin/bash
dotnet tool restore
dotnet ef migrations add InitialCreate
dotnet ef database update
