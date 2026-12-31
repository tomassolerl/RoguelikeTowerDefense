// Cuándo suena cada efecto. Por escena: duración en segundos y [segundo, sonido, volumen, tono].
// Las viñetas aparecen en 0, 1,8 y 3,6 segundos. «meow» es el del juego; los demás están en Sonidos, con el prefijo scene_.
const CUES=[
 {d:8,q:[[0,'panel',.5,1],[.5,'thought',.6,1],[1.8,'panel',.5,1.06],[2,'shine',.7,1],[3.6,'panel',.5,1.12],[3.75,'surprise',.8,1],[4.2,'squeaks',.7,1],[5.9,'squeaks',.5,1.08]]},
 {d:8,q:[[0,'panel',.5,1],[.2,'door_creak',.8,1],[1.8,'panel',.5,1.06],[1.95,'tiptoe',.8,1],[2.2,'bowl_drag',.7,1],[3.6,'panel',.5,1.12],[3.95,'car_pass',.9,1],[4.5,'car_horn',.6,1],[4.95,'surprise',.6,1.1],[5.25,'car_pass',.7,1.1]]},
 {d:8,q:[[0,'panel',.5,1],[0,'rain',.9,1],[.5,'tiptoe',.35,.85],[1.8,'panel',.5,1.06],[2,'birds',.8,1],[2.3,'meow',.5,1],[3.6,'panel',.5,1.12],[3.65,'splash',.9,1],[4.4,'splash_small',.6,1],[5.5,'splash_small',.6,1.1],[6.6,'splash_small',.5,.95],[5,'birds',.45,1.08]]},
 {d:6.5,q:[[0,'panel',.5,1],[0,'wind',.7,1],[.2,'tiptoe',.6,.92],[1.8,'panel',.5,1.06],[2,'paper',.8,1],[2.6,'shine',.6,.84],[3.2,'wind',.6,1.1],[4.6,'meow',.5,1.05]]},
 {d:8.5,q:[[0,'panel',.5,1],[0,'crickets',.8,1],[.25,'munch',.9,1],[1.8,'panel',.5,1.06],[1.95,'surprise',.7,.85],[3.6,'panel',.5,.9],[3.8,'eyes',.9,1],[4.9,'squeaks',.45,.85],[6,'eyes',.7,1.08]]},
 {d:7,q:[[0,'panel',.5,1],[.35,'mail_slot',.8,1],[1.75,'paper',.7,1],[1.85,'panel',.4,1.06],[2.3,'shine',.7,1.12],[3.6,'purr',.9,1]]}
];
