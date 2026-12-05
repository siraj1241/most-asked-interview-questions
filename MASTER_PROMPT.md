# MASTER PROMPT — Full Stack .NET Developer Interview Preparation

> **Target Experience: 2 Years**
> **Prepared by: Shaik Siraj**
> **Designation: Software Engineer**

---

## EXPERIENCE LEVEL — STRICT RULE

**Target Role:** Full Stack .NET Developer
**Experience:** Exactly 2 Years

All research and preparation in this repository targets **Full Stack .NET Developer** candidates with **2 years of professional experience**.

### Requirements

- Collect interview questions relevant to exactly 2 years of experience.
- Include basic, intermediate and practical .NET concepts expected at this experience level.
- Include real-time project scenarios.
- Include easy and medium coding problems.
- Include company-specific interview experiences for 2-year .NET developer roles.
- Include modern frontend, backend and AI integration topics relevant to this role.

### STRICTLY DO NOT

- Create separate experience categories.
- Include fresher-specific interview preparation.
- Include 6-month or 1-year experience categories.
- Include 3+ years or senior-level interview preparation.
- Separate questions by experience levels.

---

## Consistent Display Rule

All PDFs, folders, diagrams and coding materials in this repository must consistently display:

```
Target Experience: 2 Years
Prepared by: Shaik Siraj
Designation: Software Engineer
```

Every `.cs` file, every document, every diagram and every PDF generated from this repository must carry this header/footer so that the experience level is unambiguous.

---

## Scope Coverage (2 Years — Full Stack .NET Developer)

### 1. Theory — .NET Backend (C# / ASP.NET Core)

- C# fundamentals: value vs reference types, boxing, generics, delegates, events.
- LINQ: deferred execution, `IEnumerable` vs `IQueryable`, common operators.
- async/await: Task, ThreadPool, deadlock scenarios, `ConfigureAwait`.
- ASP.NET Core: middleware pipeline, dependency injection (lifetimes), routing, filters.
- Entity Framework Core: Code-First, migrations, tracking vs no-tracking, concurrency.
- Web API: REST principles, status codes, versioning, authentication (JWT).
- Real-time: SignalR hubs and groups.
- Caching: IMemoryCache, IDistributedCache, Redis basics.
- Logging & diagnostics: Serilog, ILogger, OpenTelemetry basics.
- Testing: xUnit, Moq, integration testing with WebApplicationFactory.

### 2. Frontend (Modern)

- HTML5 / CSS3 / responsive layout, Flexbox & Grid.
- JavaScript (ES6+): closures, promises, async/await, event loop.
- TypeScript basics, React functional components, hooks (useState, useEffect, useMemo).
- State management: Context API, Redux Toolkit basics.
- REST consumption: fetch / axios, error handling, interceptors.
- Build tooling: Vite basics.

### 3. AI Integration Topics

- Consuming LLM APIs (OpenAI / Azure OpenAI) from ASP.NET Core.
- Prompt design basics, function calling, embeddings, vector stores.
- Semantic Kernel basics for .NET.
- RAG (Retrieval-Augmented Generation) overview.
- Responsible AI: safety, grounding, hallucination checks.

### 4. Real-Time Project Scenarios (2-Year Level)

- Implementing JWT auth in ASP.NET Core Web API with refresh tokens.
- Building a CRUD service with EF Core, DTOs, validation, paging.
- Designing a background worker with `IHostedService` / `BackgroundService`.
- Caching frequently accessed lookup data with `IMemoryCache`.
- Integrating a third-party payment/email/SMS API with retry (Polly).
- Consuming an LLM endpoint from a .NET service and streaming the response.
- React form wired to a .NET Web API with validation on both sides.
- Deploying a .NET API + React app to Azure App Service / IIS.

### 5. Coding Problems (Easy & Medium)

- Arrays: TwoSum, FindMissingNumber, MoveZerosToEnd, MajorityElement, MaximumSubarraySum, ProductExceptSelf, MergeSortedArrays.
- Strings: ReverseString, PalindromeString, AnagramString, FirstNonRepeatingCharacter, CharacterFrequency.
- Searching & Sorting: LinearSearch, BinarySearch, First/LastOccurrence, CountOccurrences, SearchRotatedArray, BubbleSort, SelectionSort, InsertionSort, QuickSort.

All implementations live under the `test/` folder. Every file is tagged with the 2-year experience header.

### 6. Company Interview Experiences (2-Year .NET Developer Roles)

Curated experiences targeting **2 years of experience** for Full Stack .NET Developer roles across common service and product companies. Each entry must:

- State the company and the role (Full Stack .NET Developer — 2 Years).
- List the rounds (online test, technical, manager, HR).
- Include representative questions actually asked at this experience level.
- Include coding problems asked in the technical round.
- Include scenario / project discussion questions.
- Avoid any fresher-only or senior-only questions.

> Experience stories are maintained in `EXPERIENCE_LEVEL.md` and per-company notes under `company-experiences/` (when added).

---

## File Header Template (for every code file)

```csharp
/*
 * ============================================================
 *  Target Experience: 2 Years
 *  Prepared by: Shaik Siraj
 *  Designation: Software Engineer
 *  Role: Full Stack .NET Developer
 * ============================================================
 */
```

This header is mandatory on every `.cs` file in this repository.
