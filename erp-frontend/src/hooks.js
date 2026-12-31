import { useEffect } from 'react';
import { useDispatch } from 'react-redux';

const PENDING = ['Confirming', 'Receiving'];

/** Keeps re-fetching a list while any order is still being processed by the backend. */
export function useAutoRefresh(items, fetchThunk) {
  const dispatch = useDispatch();
  const pending = items?.some((x) => PENDING.includes(x.status));
  useEffect(() => {
    if (!pending) return undefined;
    const timer = setInterval(() => dispatch(fetchThunk()), 2000);
    return () => clearInterval(timer);
  }, [pending, dispatch, fetchThunk]);
}