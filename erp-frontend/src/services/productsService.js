import { http } from './http';

export const list = () => http.get('/products');
export const get = (id) => http.get(`/products/${id}`);
export const create = (product) => http.post('/products', product);
export const update = (id, product) => http.put(`/products/${id}`, product);
export const remove = (id) => http.del(`/products/${id}`);

export const listMovements = () => http.get('/stock/movements');
export const addMovement = (movement) => http.post('/stock/movements', movement);