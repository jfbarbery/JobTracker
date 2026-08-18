# JobTracker

A desktop job application tracker with a hand-built storage and query engine underneath — built from scratch instead of wrapping SQLite, as a way to learn (and demonstrate) core database internals: write-ahead logging, crash recovery, in-memory indexing, and query/aggregation.

## Why this exists

Spreadsheets and SaaS trackers (Notion, Huntr, Teal) work fine for tracking applications, but they don't give you real analytics on your own search, like response rates by company size, time-to-response, or correlation between resume version and callback rate. This project is both:

1. A tool I actually use to track my own job search
2. An implementation of core backend/storage-engine concepts made from scratcg, since I'm targeting backend/systems roles and wanted a portfolio project that shows off some relevant work.

## Architecture

### Storage layer: append-only log

All data lives in a single append-only log file (`joblog.jsonl`), stored in the OS-standard app data directory. Every write is appended as an immutable JSON line. Nothing is ever edited in place.

Here's the shape of the JSON: (not final)
```json
{"op":"insert","id":"a1b2c3","ts":"2026-08-17T14:30:00Z","company":"Acme Corp","role":"Backend Engineer","status":"applied","applied_date":"2026-08-17","resume_version":"v3","source":"linkedin","notes":""}
{"op":"update","id":"a1b2c3","ts":"2026-08-20T09:15:00Z","status":"phone_screen","notes":"Recruiter call scheduled for 8/22"}
```

- `insert` records create a new application entry.
- `update` records contain only changed fields (deltas, not full snapshots).
- `ts` is the write timestamp (system time); `applied_date` and other dates are domain/event time, which are kept intentionally separate.

### In-memory index

On startup, the log is read from the beginning and replayed into memory as `Dictionary<string, Application>`, keyed by application ID: `insert` creates an entry, `update` merges fields into the existing one. This dictionary is a materialized view derived entirely from the log. The log is the source of truth, the dictionary is a rebuildable cache that queries run against.

This is the same core pattern behind event sourcing and how systems like Redis's AOF persistence or a database's write-ahead log recovery work.

**Crash tolerance:** if the process is killed mid-write, the log replay tolerates a truncated/corrupted final line. It is discarded with a warning rather than crashing the app on next launch.

### Query layer

A small filter/sort/aggregation engine runs against the memory index, so no disk I/O needed per query. Supports filtering (e.g. `status == "interviewing" AND applied_date > 2026-08-01`) and aggregations (counts, group-by, averages).

### Desktop UI

A minimal desktop front-end (WPF/Avalonia) for viewing applications, logging status changes, and viewing analytics. The backend is fully functional and testable via CLI independent of the UI.

## Features (not final)

- Track applications with company, role, status, dates, source, and notes
- Full status history per application (not just current state)
- Custom filtering and querying
- Analytics not available in free trackers:
  - Response rate and time-to-response, broken down by company/industry
  - Application funnel (applied → screen → onsite → offer)
  - Resume version vs. callback rate correlation
  - Stale application alerts (no update in 2+ weeks)

## Tech stack

- **Language:** C# / .NET
- **UI:** WPF or Avalonia (cross-platform)
- **Storage:** custom append-only JSON-lines log, no external database or ORM

## Project structure

```
JobTracker/
  Core/
    LogWriter.cs      // appends JSON lines, handles flush
    LogReader.cs       // replays log on startup, tolerant of trailing corruption
    Application.cs     // record/model
    Index.cs           // in-memory Dictionary<string, Application> + rebuild logic
    QueryEngine.cs      // filter/sort/aggregate over the index
  Cli/
    Program.cs         // CLI commands: add, update-status, list, filter
  Ui/
    (WPF/Avalonia views)
```

## Data storage location

The log file lives outside the project directory, in the OS-standard app data path:

| OS | Path |
|---|---|
| Windows | `%AppData%\JobTracker\joblog.jsonl` |
| macOS | `~/Library/Application Support/JobTracker/joblog.jsonl` |
| Linux | `~/.config/JobTracker/joblog.jsonl` |

## Getting started

```bash
git clone <repo-url>
cd JobTracker
dotnet build
dotnet run --project Cli
```

CLI usage (v1):

```bash
jobtracker add --company "Acme Corp" --role "Backend Engineer" --source linkedin --resume v3
jobtracker update <id> --status phone_screen --notes "Call scheduled 8/22"
jobtracker list --status applied
jobtracker stats --group-by company_size
```

## Design decisions worth noting

- **JSON lines over binary format**: chosen for v1 to keep the log human-debuggable (`cat joblog.jsonl` shows exactly what's stored) while still teaching the core append-only/replay mechanics. A binary format could be a v2 optimization.
- **Deltas over full-record updates**: `update` ops store only changed fields, closer to how real write-ahead logs behave, and forces an explicit merge/apply step rather than blind overwrite.
- **No full log replay at scale (planned)**: at current scale (a single job search, thousands of records at most), replaying the entire log on startup is fast. At larger scale this wouldn't hold up. A periodic snapshotting/compaction, similar to how Redis pairs AOF with RDB snapshots, could be a v2 optimization so startup only replays operations since the last snapshot.

## Roadmap

- [X] Core storage engine (log writer/reader, index rebuild, crash-tolerant parsing)
- [ ] CLI query/filter layer
- [ ] Desktop UI (list view, detail view, status update flow)
- [ ] Analytics: funnel, response rate, resume version correlation
- [ ] Stale application alerts
- [ ] CSV export

## License

MIT
