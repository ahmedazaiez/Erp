export const money = (v) =>
  Number(v).toLocaleString('en', { minimumFractionDigits: 2, maximumFractionDigits: 3 });

export const date = (v) => new Date(v).toLocaleString('en-GB');

export const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));