import { App } from 'antd';
import { useDispatch } from 'react-redux';

/** Dispatches a thunk and shows the result as a toast. Returns true on success. */
export function useRun() {
  const { message } = App.useApp();
  const dispatch = useDispatch();
  return async (thunk, success) => {
    try {
      await dispatch(thunk).unwrap();
      message.success(success);
      return true;
    } catch (e) {
      message.error(typeof e === 'string' ? e : e?.message ?? 'Request failed.');
      return false;
    }
  };
}