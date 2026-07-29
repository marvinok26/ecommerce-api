import { NextRequest, NextResponse } from "next/server";

/**
 * Server-side proxy to the backend's payment webhook. A real payment gateway calls that webhook
 * directly, authenticated with a shared secret it never exposes to a browser. This demo has no
 * real gateway, so the customer's "Pay now" button calls this Next.js route instead — the route
 * runs on the server, holds PAYMENT_WEBHOOK_SECRET (deliberately NOT prefixed NEXT_PUBLIC_, so it
 * never ships to the client bundle), and forwards the settlement exactly like the real gateway would.
 */
export async function POST(request: NextRequest) {
  const body = await request.json();
  const apiUrl = process.env.API_URL ?? process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5002";
  const secret = process.env.PAYMENT_WEBHOOK_SECRET;

  if (!secret) {
    return NextResponse.json({ title: "Payment simulation is not configured.", status: 500 }, { status: 500 });
  }

  const response = await fetch(`${apiUrl}/api/v1/payments/webhook`, {
    method: "POST",
    headers: { "Content-Type": "application/json", "X-Webhook-Secret": secret },
    body: JSON.stringify(body),
  });

  const data = await response.json().catch(() => null);
  return NextResponse.json(data, { status: response.status });
}
