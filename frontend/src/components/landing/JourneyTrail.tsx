/**
 * The brand's signature motif: the order lifecycle itself — Cart, Paid, Shipped, Delivered — drawn
 * as a trail of connected nodes. This is literally the data model (Domain.Enums.OrderStatus), not
 * a decorative flourish. `pathLength="1"` normalizes the dash math for the draw-in. Static when the
 * browser prefers reduced motion (gated by `.trail-draw` in globals.css).
 */
export function JourneyTrail({ className = "" }: { className?: string }) {
  const nodes: [number, number][] = [
    [6, 30],
    [26, 30],
    [46, 30],
    [66, 30],
  ];

  return (
    <svg viewBox="0 0 72 60" className={className} aria-hidden="true">
      <g fill="none" stroke="currentColor" strokeWidth="0.8" strokeLinecap="round">
        <path className="trail-draw" pathLength="1" d="M6,30 L26,30" />
        <path className="trail-draw" pathLength="1" d="M26,30 L46,30" style={{ animationDelay: "0.2s" }} />
        <path className="trail-draw" pathLength="1" d="M46,30 L66,30" style={{ animationDelay: "0.4s" }} />
      </g>
      {nodes.map(([cx, cy], i) => (
        <circle
          key={i}
          className="trail-node"
          cx={cx}
          cy={cy}
          r={i === nodes.length - 1 ? 4 : 3}
          fill="currentColor"
          style={{ animationDelay: `${i * 0.2 + 0.1}s` }}
        />
      ))}
    </svg>
  );
}
