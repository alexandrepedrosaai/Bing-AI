export async function loadRouteScenarios(url = './scenarios/routes.json') {
  const response = await fetch(url);
  if (!response.ok) throw new Error(`Route scenario load failed: ${response.status}`);
  const data = await response.json();
  if (!Array.isArray(data.routes) || data.routes.length === 0) throw new Error('No routes supplied.');
  return data.routes.map(validateRoute);
}
function validateRoute(route) {
  if (!route.id || !route.name || !Array.isArray(route.points) || route.points.length < 2) throw new Error('Invalid route.');
  for (const point of route.points) {
    if (!Array.isArray(point) || point.length !== 2 || !point.every(Number.isFinite)) throw new Error(`Invalid point in ${route.id}.`);
  }
  return route;
}
export function routeLengthScore(route) {
  return route.points.slice(1).reduce((s,p,i) => s + Math.hypot(p[0]-route.points[i][0], p[1]-route.points[i][1]), 0);
}
