---
id: 33
title: .NET repositories manage package versions centrally
status: accepted
date: 2026-12-09
deciders:
- Philippe Matray
tags:
- subject:dotnet
---

# .NET repositories manage package versions centrally

## Context and Problem Statement

Versions pinned project by project drift apart.

## Decision Outcome

Every .NET repository holds a `Directory.Packages.props` at its root.

```virgil
scope:
  stack: dotnet
checks:
  - id: central-packages
    file-exists: Directory.Packages.props
```

## Consequences

- Ported from github-toolkit `ghs-repo-scan`; the path is compared ignoring case and presence is all that is judged, not the content.
- A repository with no .NET project is out of scope.
