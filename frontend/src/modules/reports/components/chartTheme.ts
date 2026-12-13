/**
 * Chart colors. Series slots are fixed (a series always keeps its color);
 * the pair was checked for colorblind separation. Orange is below 3:1 contrast
 * on white, so every chart that uses it also offers a table view.
 */
export const chart = {
  series1: '#257de0',
  series2: '#f47230',
  grid: '#e5e7eb',
  axis: '#64748b',
  text: '#334155',
  barRadius: [4, 4, 0, 0] as [number, number, number, number],
  barRadiusHorizontal: [0, 4, 4, 0] as [number, number, number, number],
  tick: { fill: '#64748b', fontSize: 12 },
};
