---
name: quickbooks
description: Read QuickBooks Online customers, invoices, and other entities via the Intuit Accounting API.
version: 0.1.0
---

# QuickBooks

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

QuickBooks Online is Intuit's small-business accounting system (customers, invoices, payments, products). This skill reads it through the official QuickBooks Accounting API v3 using its SQL-like query language — list customers, or run any read-only entity query (Invoice, Payment, Item, etc.).

## When to use

- The user asks about their QuickBooks customers, invoices, payments, or other business records.
- Looking up a customer by name/email, listing recent invoices, or answering "who owes what" style questions.
- Do NOT use for creating, editing, or voiding records — only the two read actions below are implemented.

## Setup & auth

- Env vars: `QUICKBOOKS_ACCESS_TOKEN` and `QUICKBOOKS_REALM_ID` (the company ID).
- Get them by creating an app at https://developer.intuit.com and completing the OAuth2 flow for the user's QuickBooks company. Access tokens expire — if a call returns 401, the token needs a fresh OAuth2 exchange; do not ask the user to paste a new token in chat.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in this file.

## API reference

Base URL: `https://quickbooks.api.intuit.com/v3/company/{realm_id}`

Headers on every call:

```
Authorization: Bearer <QUICKBOOKS_ACCESS_TOKEN>
Accept: application/json
Content-Type: application/json
```

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `list_customers` (read) | `GET /v3/company/{realm_id}/query?query=<url-encoded SQL>&minorversion=75` | none (`limit` optional, default 20, max 100) | Runs `select * from Customer maxresults <limit>`. Returns `Id`, `DisplayName`, and primary email address per customer. |
| `run_query` (read) | `GET /v3/company/{realm_id}/query?query=<url-encoded SQL>&minorversion=75` | `query` (string) | Any read-only QuickBooks query, e.g. `select * from Invoice`, `select * from Payment where TotalAmt > 100`. Returns the raw `QueryResponse`. |

Query language notes: QuickBooks uses a SQL-like select syntax (`select * from <Entity> [where ...] [maxresults N]`). Always URL-encode the query string. `minorversion=75` is sent on every query call.

## Workflow

1. Read first: list customers or run a query directly — reads need no approval.
2. If the user asks for something not covered by the two actions (e.g. creating an invoice), say so plainly instead of inventing an endpoint.
3. Report exactly what the API returned, with IDs and amounts as given.

## Safety rules

- Never invent data: if an API returns no results, say so. Do not fabricate customers, invoices, or amounts.
- Never log, display, or share `QUICKBOOKS_ACCESS_TOKEN` or `QUICKBOOKS_REALM_ID`.
- Only access the company the user authorized (the realm ID they connected).
- Handle errors honestly: report the actual error (including 401 token-expired) with what to do next.
