---
name: printify
description: Browse Printify shops and products for print-on-demand merch via the Printify API.
version: 0.1.0
---

# Printify

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Printify is a print-on-demand platform (custom t-shirts, mugs, posters, etc. printed and shipped by third-party providers). This skill lists the user's Printify shops and the products inside a shop through the Printify API v1.

## When to use

- The user asks what shops they have on Printify, or what products are in a shop.
- Checking a product's title or lock status before doing anything with it.
- Do NOT use for creating products or placing orders — only the two read actions below are implemented.

## Setup & auth

- Env var: `PRINTIFY_API_TOKEN`.
- Get it at https://printify.com/app/account/api — generate a Personal Access Token.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in this file.

## API reference

Base URL: `https://api.printify.com/v1`

Headers on every call:

```
Authorization: Bearer <PRINTIFY_API_TOKEN>
Content-Type: application/json
```

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `list_shops` (read) | `GET /v1/shops.json` | none | Returns shops with `id` and `title`. Get a `shop_id` here first. |
| `list_products` (read) | `GET /v1/shops/{shop_id}/products.json?limit=<n>` | `shop_id` (`limit` optional, default 20, max 100) | Returns products with `id`, `title`, and `is_locked`. |

## Workflow

1. Read first: call `list_shops` to get the shop ID, then `list_products` for that shop — reads need no approval.
2. If the user asks for catalog browsing, product creation, or orders, say so plainly: those endpoints are not in this skill — do not invent them.
3. Report shop/product IDs and titles exactly as returned.

## Safety rules

- Never invent data: if an API returns no shops or products, say so. Do not fabricate listings.
- Never log, display, or share `PRINTIFY_API_TOKEN`.
- Only access the user's own shops. Handle errors honestly with the actual error.
