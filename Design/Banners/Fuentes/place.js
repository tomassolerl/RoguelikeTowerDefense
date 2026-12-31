// Colocación de cada formato. El suelo de las cajas y de la acera sale del fondo
Object.assign(F,{
 fondo:{w:1920,h:1080,d:()=>bg(1,0,0,"fondo-limpio")},
 portada:{w:630,h:500,d:t=>bg(.62,-342,-150)+logo(155,84,82)+pill(t.t,155,247,23,262)+a('sick',290,379,128)+a('basic',430,268,232)+a('stone',558,382,132,1)+a('mouse',84,478,138)+a('mouse',214,488,116,0,1)+a('bowl',445,492,142)},
 cabecera:{w:960,h:300,d:t=>bg(.55,-28,-275,"fondo-charco")+logo(168,80,80)+pill(t.t,168,252,24,276)+a('bird',404,107,66)+a('mouse',392,284,92)+a('mouse',478,274,80,0,1)+a('sick',578,272,140)+a('basic',704,264,212)+a('stone',830,272,140,1)+a('float',910,288,116,1)+a('bowl',760,292,96)},
 social:{w:1200,h:630,d:t=>bg(.74,-80,-150)+logo(280,132,142)+pill(t.t,280,392,36,420)+ribbon(286,462,.6)+seal(558,430,.62,t.c)+a("mouse",300,606,132)+a("mouse",448,616,116,0,1)+a('sick',664,482,186)+a('basic',842,349,300)+a('stone',1014,486,190,1)+a('float',1112,612,180,1)+a('bowl',846,618,160)},
 destacado:{w:1920,h:1080,d:t=>bg(1,0,0)+logo(430,215,235)+pill(t.t,430,640,58,680)+ribbon(424,768,.9)+seal(822,808,.9,t.c)+a("mouse",470,1016,216)+a("mouse",710,1034,186,0,1)+a("bird",848,686,108)+a('sick',1008,854,266)+a('basic',1245,676,420)+a('stone',1478,860,270,1)+a('float',1690,1030,270,1)+a('bowl',1262,1048,220)}});
