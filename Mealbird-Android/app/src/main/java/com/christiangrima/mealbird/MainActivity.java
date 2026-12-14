package com.christiangrima.mealbird;

import android.app.Activity;
import android.os.Bundle;
import android.content.SharedPreferences;
import android.graphics.Color;
import android.graphics.Typeface;
import android.view.Gravity;
import android.view.View;
import android.widget.*;
import android.text.InputType;
import java.util.*;

public class MainActivity extends Activity {
    private final int GREEN = Color.rgb(47,107,79), CREAM = Color.rgb(250,249,246), INK = Color.rgb(38,48,42);
    private SharedPreferences prefs;
    private LinearLayout root, body, nav;
    private String tab = "Inicio";
    private EditText ageInput, heightInput, weightInput, budgetInput;
    private Spinner sexSpinner, activitySpinner, goalSpinner;
    private final String[] days = {"Lunes","Martes","Miércoles","Jueves","Viernes","Sábado","Domingo"};
    private final String[][] meals = {
        {"Yogur natural con avena y plátano","Pollo con arroz y verduras","Tortilla de patata y ensalada"},
        {"Tostadas integrales con tomate y huevo","Lentejas con verduras","Merluza al horno con patata"},
        {"Queso fresco, fruta y nueces","Pasta integral con pavo","Crema de verduras y tortilla"},
        {"Avena con leche y manzana","Garbanzos con espinacas y huevo","Pollo al limón con boniato"},
        {"Tostada con aguacate y huevo","Arroz salteado con verduras y atún","Ensalada completa de legumbres"},
        {"Yogur con fruta y semillas","Salmón con patata y brócoli","Pizza casera de verduras y mozzarella"},
        {"Tortitas de avena y plátano","Pavo al horno con cuscús","Revuelto de champiñones y ensalada"}
    };
    private final String[] shopping = {"Avena","Yogur natural","Leche","Plátanos","Manzanas","Huevos","Pechuga de pollo","Pavo","Merluza","Salmón","Atún","Arroz","Pasta integral","Lentejas","Garbanzos","Patatas","Boniato","Brócoli","Espinacas","Tomate","Lechuga","Zanahoria","Calabacín","Cebolla","Aguacate","Fruta variada","Nueces","Mozzarella","Cuscús"};

    @Override public void onCreate(Bundle b) {
        super.onCreate(b);
        prefs = getSharedPreferences("mealbird_local", MODE_PRIVATE);
        getWindow().setStatusBarColor(CREAM);
        getWindow().setNavigationBarColor(CREAM);
        getWindow().getDecorView().setSystemUiVisibility(View.SYSTEM_UI_FLAG_LIGHT_STATUS_BAR);
        showApp();
    }

    private int dp(float v) { return (int)(v * getResources().getDisplayMetrics().density + 0.5f); }
    private TextView text(String s, int size, int color, boolean bold) {
        TextView t = new TextView(this); t.setText(s); t.setTextSize(size); t.setTextColor(color);
        if (bold) t.setTypeface(Typeface.DEFAULT, Typeface.BOLD); return t;
    }
    private LinearLayout column() { LinearLayout l=new LinearLayout(this); l.setOrientation(LinearLayout.VERTICAL); return l; }
    private LinearLayout row() { LinearLayout l=new LinearLayout(this); l.setOrientation(LinearLayout.HORIZONTAL); l.setGravity(Gravity.CENTER_VERTICAL); return l; }
    private void pad(View v,int n) { v.setPadding(dp(n),dp(n),dp(n),dp(n)); }
    private void card(LinearLayout parent, View child) {
        LinearLayout box=column(); box.setBackgroundColor(Color.WHITE); pad(box,16);
        box.addView(child); LinearLayout.LayoutParams lp=new LinearLayout.LayoutParams(-1,-2); lp.bottomMargin=dp(12); parent.addView(box,lp);
    }
    private TextView heading(String s) { TextView t=text(s,21,INK,true); t.setPadding(0,dp(8),0,dp(12)); return t; }
    private Button button(String label) {
        Button b=new Button(this); b.setText(label); b.setAllCaps(false); b.setTextColor(Color.WHITE); b.setBackgroundTintList(android.content.res.ColorStateList.valueOf(GREEN)); return b;
    }
    private EditText field(String hint, String key, String fallback, int type) {
        EditText e=new EditText(this); e.setSingleLine(true); e.setHint(hint); e.setInputType(type);
        e.setText(prefs.getString(key,fallback)); e.setTextColor(INK); e.setTextSize(16); return e;
    }
    private Spinner spinner(String[] values, String key, int fallback) {
        Spinner s=new Spinner(this); ArrayAdapter<String> a=new ArrayAdapter<>(this,android.R.layout.simple_spinner_dropdown_item,values);
        s.setAdapter(a); s.setSelection(prefs.getInt(key,fallback)); return s;
    }
    private void showApp() {
        root=column(); root.setBackgroundColor(CREAM);
        LinearLayout header=column(); pad(header,18);
        TextView brand=text("Mealbird",28,GREEN,true); header.addView(brand);
        header.addView(text("Tu semana, tu presupuesto, tu alimentación.",13,INK,false));
        root.addView(header);
        ScrollView scroll=new ScrollView(this); body=column(); pad(body,16); scroll.addView(body);
        root.addView(scroll,new LinearLayout.LayoutParams(-1,0,1));
        nav=row(); nav.setBackgroundColor(Color.WHITE);
        String[] items={"Inicio","Menú","Compra","Perfil"};
        for(String item:items) {
            Button b=new Button(this); b.setText(item); b.setAllCaps(false); b.setTextSize(12);
            b.setTextColor(tab.equals(item)?GREEN:INK); b.setBackgroundColor(Color.TRANSPARENT);
            b.setOnClickListener(v->{tab=item; render();}); nav.addView(b,new LinearLayout.LayoutParams(0,dp(58),1));
        }
        root.addView(nav); setContentView(root); render();
    }
    private void render() {
        body.removeAllViews();
        if(tab.equals("Perfil")) renderProfile();
        else if(tab.equals("Menú")) renderMenu();
        else if(tab.equals("Compra")) renderShopping();
        else renderHome();
    }
    private boolean hasProfile() { return prefs.contains("weight") && prefs.contains("height") && prefs.contains("age"); }
    private void renderHome() {
        body.addView(heading("Hola, bienvenido"));
        if(!hasProfile()) {
            TextView intro=text("Configura tu perfil nutricional para calcular tus calorías y crear un menú semanal adaptado a ti. No necesitas registrarte.",16,INK,false);
            card(body,intro);
            Button setup=button("Configurar mi perfil"); setup.setOnClickListener(v->{tab="Perfil";render();}); body.addView(setup); return;
        }
        double kcal=targetCalories(), protein=kcal*0.25/4, carbs=kcal*0.45/4, fat=kcal*0.30/9;
        card(body,metricBlock("Tu objetivo diario",Math.round(kcal)+" kcal", "Estimación orientativa según tu perfil"));
        LinearLayout macros=row();
        macros.addView(metricSmall("Proteínas",Math.round(protein)+" g"),new LinearLayout.LayoutParams(0,-2,1));
        macros.addView(metricSmall("Hidratos",Math.round(carbs)+" g"),new LinearLayout.LayoutParams(0,-2,1));
        macros.addView(metricSmall("Grasas",Math.round(fat)+" g"),new LinearLayout.LayoutParams(0,-2,1));
        card(body,macros);
        body.addView(heading("Tu semana"));
        TextView info=text("Menú de 7 días con desayuno, comida y cena. Puedes usarlo como base y ajustar las raciones.",15,INK,false); card(body,info);
        Button menu=button("Ver menú semanal"); menu.setOnClickListener(v->{tab="Menú";render();}); body.addView(menu);
        body.addView(text("Los cálculos son estimaciones generales y no sustituyen el consejo de un dietista-nutricionista. Si eres menor, estás embarazada o tienes una condición médica, consulta a un profesional antes de modificar tu dieta.",12,Color.DKGRAY,false));
    }
    private View metricBlock(String label,String value,String sub) {
        LinearLayout l=column(); l.addView(text(label,14,INK,false)); l.addView(text(value,30,GREEN,true)); l.addView(text(sub,12,Color.GRAY,false)); return l;
    }
    private View metricSmall(String label,String value) {
        LinearLayout l=column(); l.addView(text(label,12,Color.GRAY,false)); l.addView(text(value,17,INK,true)); return l;
    }
    private double targetCalories() {
        double w=number("weight",75), h=number("height",175), a=number("age",36);
        boolean male=prefs.getInt("sex",0)==0;
        double bmr=10*w+6.25*h-5*a+(male?5:-161);
        String[] acts={"Sedentario","Ligera (1-3 días/semana)","Moderada (3-5 días/semana)","Alta (6-7 días/semana)"};
        double factor=new double[]{1.2,1.375,1.55,1.725}[Math.max(0,Math.min(3,prefs.getInt("activity",1)))];
        double t=bmr*factor;
        int goal=prefs.getInt("goal",0);
        if(goal==0)t-=350; else if(goal==2)t+=250;
        return Math.max(1200,t);
    }
    private double number(String key,double def) { try{return Double.parseDouble(prefs.getString(key,""+def).replace(',','.'));}catch(Exception e){return def;} }
    private void renderProfile() {
        body.addView(heading("Tu perfil nutricional"));
        body.addView(text("Estos datos se guardan únicamente en este dispositivo. No se crea ninguna cuenta.",14,INK,false));
        ageInput=field("Edad (años)","age","36",InputType.TYPE_CLASS_NUMBER);
        heightInput=field("Altura (cm)","height","175",InputType.TYPE_CLASS_NUMBER|InputType.TYPE_NUMBER_FLAG_DECIMAL);
        weightInput=field("Peso actual (kg)","weight","75",InputType.TYPE_CLASS_NUMBER|InputType.TYPE_NUMBER_FLAG_DECIMAL);
        addField("Edad",ageInput); addField("Altura (cm)",heightInput); addField("Peso actual (kg)",weightInput);
        body.addView(text("Sexo usado para la fórmula metabólica",14,INK,true));
        sexSpinner=spinner(new String[]{"Hombre","Mujer"}, "sex",0); body.addView(sexSpinner);
        body.addView(text("Actividad habitual",14,INK,true));
        activitySpinner=spinner(new String[]{"Sedentaria","Ligera (1-3 días/semana)","Moderada (3-5 días/semana)","Alta (6-7 días/semana)"}, "activity",1); body.addView(activitySpinner);
        body.addView(text("Objetivo",14,INK,true));
        goalSpinner=spinner(new String[]{"Perder peso gradualmente","Mantener peso","Ganar peso"}, "goal",0); body.addView(goalSpinner);
        budgetInput=field("Presupuesto semanal (€)","budget","60",InputType.TYPE_CLASS_NUMBER|InputType.TYPE_NUMBER_FLAG_DECIMAL);
        addField("Presupuesto semanal (€)",budgetInput);
        Button save=button("Guardar perfil y calcular"); save.setOnClickListener(v->saveProfile()); body.addView(save);
        Button clear=button("Borrar mis datos locales"); clear.setOnClickListener(v->{prefs.edit().clear().apply(); tab="Perfil";render();Toast.makeText(this,"Datos borrados de este dispositivo",Toast.LENGTH_SHORT).show();}); body.addView(clear);
        body.addView(text("Fórmula orientativa Mifflin-St Jeor con ajuste por actividad y objetivo. Las necesidades reales pueden variar.",12,Color.GRAY,false));
    }
    private void addField(String label, EditText e) {
        body.addView(text(label,13,INK,true)); body.addView(e);
    }
    private void saveProfile() {
        try {
            int age=Integer.parseInt(ageInput.getText().toString());
            double h=Double.parseDouble(heightInput.getText().toString().replace(',','.'));
            double w=Double.parseDouble(weightInput.getText().toString().replace(',','.'));
            if(age<18||age>100||h<120||h>230||w<35||w>300) throw new Exception();
            prefs.edit().putString("age",""+age).putString("height",""+h).putString("weight",""+w)
              .putInt("sex",sexSpinner.getSelectedItemPosition()).putInt("activity",activitySpinner.getSelectedItemPosition())
              .putInt("goal",goalSpinner.getSelectedItemPosition()).putString("budget",budgetInput.getText().toString()).apply();
            tab="Inicio";render();Toast.makeText(this,"Perfil guardado en tu móvil",Toast.LENGTH_SHORT).show();
        } catch(Exception ex) { Toast.makeText(this,"Revisa edad, altura y peso. Esta versión está pensada para adultos.",Toast.LENGTH_LONG).show(); }
    }
    private void renderMenu() {
        body.addView(heading("Menú semanal"));
        if(!hasProfile()) { body.addView(text("Configura primero tu perfil para adaptar las raciones.",15,INK,false)); Button b=button("Ir a mi perfil"); b.setOnClickListener(v->{tab="Perfil";render();}); body.addView(b); return; }
        body.addView(text("Plan orientativo de 7 días. Desayuno, comida y cena. El menú muestra objetivos energéticos por comida y un factor orientativo de ración según tus calorías.",14,INK,false));
        for(int d=0;d<7;d++) {
            LinearLayout day=column(); day.addView(text(days[d],18,GREEN,true));
            double daily=targetCalories();
            double factor=daily/2000.0;
            day.addView(text("Desayuno · "+meals[d][0],14,INK,false));
            day.addView(text("Objetivo orientativo: "+Math.round(daily*0.25)+" kcal · ración x"+String.format(java.util.Locale.getDefault(),"%.2f",factor),12,GREEN,true));
            day.addView(text("Comida · "+meals[d][1],14,INK,false));
            day.addView(text("Objetivo orientativo: "+Math.round(daily*0.40)+" kcal · ración x"+String.format(java.util.Locale.getDefault(),"%.2f",factor),12,GREEN,true));
            day.addView(text("Cena · "+meals[d][2],14,INK,false));
            day.addView(text("Objetivo orientativo: "+Math.round(daily*0.35)+" kcal · ración x"+String.format(java.util.Locale.getDefault(),"%.2f",factor),12,GREEN,true));
            card(body,day);
        }
        body.addView(text("Nota: menú de ejemplo. Comprueba alérgenos, etiquetado y cantidades de los productos que utilices.",12,Color.GRAY,false));
    }
    private void renderShopping() {
        body.addView(heading("Lista de la compra"));
        body.addView(text("Lista base para el menú semanal. Marca los productos según los vayas comprando.",14,INK,false));
        for(String item:shopping) {
            CheckBox c=new CheckBox(this); c.setText(item); c.setTextSize(15); c.setTextColor(INK);
            c.setChecked(prefs.getBoolean("buy_"+item,false));
            c.setOnCheckedChangeListener((b,checked)->prefs.edit().putBoolean("buy_"+item,checked).apply());
            body.addView(c);
        }
        Button reset=button("Reiniciar lista"); reset.setOnClickListener(v->{for(String s:shopping)prefs.edit().remove("buy_"+s);prefs.edit().apply();render();}); body.addView(reset);
        body.addView(text("La lista es una base editable; las cantidades y precios deben confirmarse según el supermercado y los envases disponibles.",12,Color.GRAY,false));
    }
}
