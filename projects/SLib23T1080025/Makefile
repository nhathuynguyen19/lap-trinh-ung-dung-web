.PHONY: check check-architecture check-linter build

# Restore NuGet packages first when needed; this gate never connects to the DB.
check: check-linter check-architecture build

check-architecture:
	python3 scripts/check_architecture.py

check-linter:
	python3 -m unittest discover -s scripts/tests -p 'test_*.py' -v

build:
	dotnet build SLib23T1080025.sln --no-restore
