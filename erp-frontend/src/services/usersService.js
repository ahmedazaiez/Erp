import { http } from './http';

export const list = () => http.get('/users');
export const get = (id) => http.get(`/users/${id}`);
export const create = (user) => http.post('/users', user);
export const update = (id, user) => http.put(`/users/${id}`, user);
export const remove = (id) => http.del(`/users/${id}`);
export const disable = (id) => http.put(`/users/${id}/disable`);