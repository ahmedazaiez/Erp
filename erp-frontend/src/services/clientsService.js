import { http } from './http';

export const list = () => http.get('/clients');
export const get = (id) => http.get(`/clients/${id}`);
export const create = (client) => http.post('/clients', client);
export const update = (id, client) => http.put(`/clients/${id}`, client);
export const remove = (id) => http.del(`/clients/${id}`);