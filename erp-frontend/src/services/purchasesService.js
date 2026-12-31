import { http } from './http';

export const list = () => http.get('/purchases');
export const get = (id) => http.get(`/purchases/${id}`);
export const create = (purchase) => http.post('/purchases', purchase);
export const update = (id, purchase) => http.put(`/purchases/${id}`, purchase);
export const remove = (id) => http.del(`/purchases/${id}`);
export const receive = (id) => http.post(`/purchases/${id}/receive`);