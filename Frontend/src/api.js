import axios from 'axios';
export const api=axios.create({baseURL:window.location.port==='5173'?'https://localhost:44362/api':'/api'});
api.interceptors.request.use(config=>{const token=sessionStorage.getItem('token');if(token)config.headers.Authorization=`Bearer ${token}`;return config;});
export const courses={all:()=>api.get('/courses'),create:data=>api.post('/courses',data),update:(id,data)=>api.put(`/courses/${id}`,data),remove:id=>api.delete(`/courses/${id}`)};
