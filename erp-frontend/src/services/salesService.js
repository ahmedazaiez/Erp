import { http } from './http';

export const list = () => http.get('/sales');
export const get = (id) => http.get(`/sales/${id}`);
export const create = (sale) => http.post('/sales', sale);
export const update = (id, sale) => http.put(`/sales/${id}`, sale);
export const remove = (id) => http.del(`/sales/${id}`);
export const confirm = (id) => http.post(`/sales/${id}/confirm`);