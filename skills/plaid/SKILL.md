---
name: plaid
description: Connect bank accounts via Plaid and read linked accounts, balances, and transactions.
version: 0.1.0
---

# Plaid

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Plaid is a financial-data API that links a user's bank accounts and exposes account metadata, balances, transactions, liabilities, and investments. This skill covers the Plaid Sandbox flow end-to-end (create a sandbox Item, exchange the public token, read balances) plus the production base URL for real Items.

## When to use

- The user asks to connect a bank account, check account balances, or read linked financial accounts via Plaid.
- Testing against Plaid Sandbox with no real bank login.
- Do NOT use for moving money, payments, or anything Plaid does not expose — this skill only reads account/balance data.

## Setup & auth

- Env vars: `PLAID_CLIENT_ID` and `PLAID_SECRET`.
- Get them at https://dashboard.plaid.com — sign up, copy the **Sandbox** client_id and secret (free sandbox).
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the key in chat, and never put a key value in this file.
- For production Items, switch the base URL to `https://production.plaid.com` and complete Plaid Link separately (a real bank login flow — not covered here).

## API reference

Base URL (Sandbox): `https://sandbox.plaid.com` — all calls are `POST` with JSON bodies containing `client_id` and `secret`.

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `sandbox_connect` (write) | `POST /sandbox/public/token/create` then `POST /item/public_token/exchange` | `institution_id` (default `ins_109508` — First Platypus Bank) | Creates a sandbox Item and returns `access_token` + `item_id`. Store the access token and pass it to `get_balances`. No bank login needed. |
| `get_balances` (read) | `POST /accounts/balance/get` | `access_token` | Returns accounts with `account_id`, `name`, `type`, and `balances` (available/current/limit, currency). |

## Workflow

1. Read first: confirm which accounts/balances the user wants before calling anything.
2. Sandbox first: run `sandbox_connect` to get an access token, then `get_balances` with it.
3. Writes need user approval: `sandbox_connect` creates an Item — confirm with the user before running it.
4. Report the accounts and balances returned; if the API returns no accounts, say so.

## Safety rules

- Never invent data: if an API returns no results, say so. Do not fabricate balances or accounts.
- Never log, display, or share `PLAID_CLIENT_ID`, `PLAID_SECRET`, or any `access_token`.
- Only access data the user has authorized. Access tokens are sensitive — treat them like credentials.
- Handle errors honestly: report the actual error, not a generic message.
