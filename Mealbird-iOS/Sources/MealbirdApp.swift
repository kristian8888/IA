import SwiftUI

@main
struct MealbirdApp: App {
    var body: some Scene {
        WindowGroup { ContentView() }
    }
}

enum MealTab: String, CaseIterable {
    case home = "Inicio", menu = "Menú", shopping = "Compra", profile = "Perfil"
    var symbol: String {
        switch self {
        case .home: return "house.fill"
        case .menu: return "calendar"
        case .shopping: return "cart"
        case .profile: return "person.crop.circle"
        }
    }
}

struct NutritionProfile: Codable {
    var age = 30
    var height = 170.0
    var weight = 70.0
    var sex = "Hombre"
    var activity = "Ligera"
    var goal = "Perder peso gradualmente"
    var budget = 60.0

    var bmr: Double {
        10 * weight + 6.25 * height - 5 * Double(age) + (sex == "Hombre" ? 5 : -161)
    }
    var calories: Double {
        let factor: Double
        switch activity {
        case "Sedentaria": factor = 1.2
        case "Moderada": factor = 1.55
        case "Alta": factor = 1.725
        default: factor = 1.375
        }
        var result = bmr * factor
        if goal == "Perder peso gradualmente" { result -= 350 }
        if goal == "Ganar peso" { result += 250 }
        return max(1200, result)
    }
}

struct ContentView: View {
    @AppStorage("mealbird.profile") private var profileData = ""
    @AppStorage("mealbird.checkedItems") private var checkedData = ""
    @State private var profile = NutritionProfile()
    @State private var selectedTab: MealTab = .home
    @State private var loaded = false

    private let green = Color(red: 0.18, green: 0.42, blue: 0.31)
    private let cream = Color(red: 0.98, green: 0.97, blue: 0.94)
    private let days = ["Lunes","Martes","Miércoles","Jueves","Viernes","Sábado","Domingo"]
    private let meals = [
        ["Yogur natural con avena y plátano","Pollo con arroz y verduras","Tortilla de patata y ensalada"],
        ["Tostadas integrales con tomate y huevo","Lentejas con verduras","Merluza al horno con patata"],
        ["Queso fresco, fruta y nueces","Pasta integral con pavo","Crema de verduras y tortilla"],
        ["Avena con leche y manzana","Garbanzos con espinacas y huevo","Pollo al limón con boniato"],
        ["Tostada con aguacate y huevo","Arroz salteado con verduras y atún","Ensalada completa de legumbres"],
        ["Yogur con fruta y semillas","Salmón con patata y brócoli","Pizza casera de verduras y mozzarella"],
        ["Tortitas de avena y plátano","Pavo al horno con cuscús","Revuelto de champiñones y ensalada"]
    ]
    private let shoppingItems = ["Avena","Yogur natural","Leche","Plátanos","Manzanas","Huevos","Pechuga de pollo","Pavo","Merluza","Salmón","Atún","Arroz","Pasta integral","Lentejas","Garbanzos","Patatas","Boniato","Brócoli","Espinacas","Tomate","Lechuga","Zanahoria","Calabacín","Cebolla","Aguacate","Fruta variada","Nueces","Mozzarella","Cuscús"]

    var body: some View {
        TabView(selection: $selectedTab) {
            home.tag(MealTab.home).tabItem { Label("Inicio", systemImage: "house.fill") }
            menu.tag(MealTab.menu).tabItem { Label("Menú", systemImage: "calendar") }
            shopping.tag(MealTab.shopping).tabItem { Label("Compra", systemImage: "cart") }
            profileView.tag(MealTab.profile).tabItem { Label("Perfil", systemImage: "person.crop.circle") }
        }
        .tint(green)
        .background(cream.ignoresSafeArea())
        .onAppear(perform: loadProfile)
    }

    private var header: some View {
        VStack(alignment: .leading, spacing: 4) {
            Text("Mealbird").font(.largeTitle.bold()).foregroundStyle(green)
            Text("Tu semana, tu presupuesto, tu alimentación.").font(.subheadline).foregroundStyle(.secondary)
        }.frame(maxWidth: .infinity, alignment: .leading).padding(.bottom, 8)
    }

    private var home: some View {
        NavigationStack {
            ScrollView {
                VStack(alignment: .leading, spacing: 16) {
                    header
                    if !loaded || profileData.isEmpty {
                        card {
                            Text("Configura tu perfil nutricional").font(.headline)
                            Text("Calcularemos una estimación de tus calorías y macronutrientes. No necesitas registrarte.")
                            Button("Configurar mi perfil") { selectedTab = .profile }.buttonStyle(.borderedProminent).tint(green)
                        }
                    } else {
                        card {
                            Text("Tu objetivo diario").foregroundStyle(.secondary)
                            Text("\(Int(profile.calories.rounded())) kcal").font(.system(size: 34, weight: .bold)).foregroundStyle(green)
                            Text("Estimación según tu perfil").font(.caption).foregroundStyle(.secondary)
                        }
                        let kcal = profile.calories
                        HStack(spacing: 10) {
                            macroCard("Proteínas", Int(kcal * 0.25 / 4), "g")
                            macroCard("Hidratos", Int(kcal * 0.45 / 4), "g")
                            macroCard("Grasas", Int(kcal * 0.30 / 9), "g")
                        }
                        card {
                            Text("Tu semana").font(.headline)
                            Text("7 días de desayunos, comidas y cenas con objetivos energéticos orientativos.")
                            Button("Ver menú semanal") { selectedTab = .menu }.buttonStyle(.borderedProminent).tint(green)
                        }
                    }
                    Text("Los cálculos son orientativos y no sustituyen el consejo de un dietista-nutricionista.").font(.caption).foregroundStyle(.secondary)
                    Text("Hecha por Christian").font(.footnote.weight(.semibold)).foregroundStyle(green)
                }.padding()
            }.background(cream).navigationBarHidden(true)
        }
    }

    private var menu: some View {
        NavigationStack {
            List {
                Section {
                    Text("Plan semanal de ejemplo. Ajusta las raciones según tus necesidades y revisa siempre los alérgenos.")
                        .font(.footnote).foregroundStyle(.secondary)
                }
                ForEach(days.indices, id: \.self) { i in
                    Section(days[i]) {
                        mealRow("Desayuno", meals[i][0], profile.calories * 0.25)
                        mealRow("Comida", meals[i][1], profile.calories * 0.40)
                        mealRow("Cena", meals[i][2], profile.calories * 0.35)
                    }
                }
            }.scrollContentBackground(.hidden).background(cream).navigationTitle("Menú semanal")
        }
    }

    private var shopping: some View {
        NavigationStack {
            List {
                Section("Lista base de la semana") {
                    ForEach(shoppingItems, id: \.self) { item in
                        Toggle(item, isOn: Binding(
                            get: { checkedItems.contains(item) },
                            set: { value in
                                var set = checkedItems
                                if value { set.insert(item) } else { set.remove(item) }
                                checkedData = set.sorted().joined(separator: "|")
                            }
                        )).tint(green)
                    }
                }
            }.scrollContentBackground(.hidden).background(cream).navigationTitle("Lista de compra")
                .toolbar { ToolbarItem(placement: .topBarTrailing) { Button("Reiniciar") { checkedData = "" } } }
        }
    }

    private var profileView: some View {
        NavigationStack {
            Form {
                Section("Datos personales") {
                    Stepper("Edad: \(profile.age) años", value: $profile.age, in: 18...100)
                    HStack { Text("Altura"); Spacer(); TextField("cm", value: $profile.height, format: .number).keyboardType(.decimalPad).multilineTextAlignment(.trailing); Text("cm") }
                    HStack { Text("Peso"); Spacer(); TextField("kg", value: $profile.weight, format: .number).keyboardType(.decimalPad).multilineTextAlignment(.trailing); Text("kg") }
                    Picker("Sexo para la fórmula", selection: $profile.sex) {
                        Text("Hombre").tag("Hombre"); Text("Mujer").tag("Mujer")
                    }
                }
                Section("Actividad y objetivo") {
                    Picker("Actividad", selection: $profile.activity) {
                        ForEach(["Sedentaria","Ligera","Moderada","Alta"], id: \.self) { Text($0) }
                    }
                    Picker("Objetivo", selection: $profile.goal) {
                        ForEach(["Perder peso gradualmente","Mantener peso","Ganar peso"], id: \.self) { Text($0) }
                    }
                    HStack { Text("Presupuesto semanal"); Spacer(); TextField("€", value: $profile.budget, format: .number).keyboardType(.decimalPad).multilineTextAlignment(.trailing); Text("€") }
                }
                Section {
                    Button("Guardar perfil") { saveProfile() }.frame(maxWidth: .infinity)
                    Button("Borrar mis datos locales", role: .destructive) { profileData = ""; checkedData = ""; profile = NutritionProfile() }
                }
                Section("Privacidad y créditos") {
                    Text("Sin cuenta, correo ni contraseña. Los datos se guardan en este iPhone mediante almacenamiento local.")
                    Text("Hecha por Christian").fontWeight(.semibold).foregroundStyle(green)
                }
                Section("Estimación nutricional") {
                    LabeledContent("Metabolismo basal", value: "\(Int(profile.bmr.rounded())) kcal")
                    LabeledContent("Gasto diario estimado", value: "\(Int(profile.calories.rounded())) kcal")
                    LabeledContent("Proteínas", value: "\(Int(profile.calories * 0.25 / 4)) g")
                    LabeledContent("Hidratos", value: "\(Int(profile.calories * 0.45 / 4)) g")
                    LabeledContent("Grasas", value: "\(Int(profile.calories * 0.30 / 9)) g")
                }
            }.navigationTitle("Mi perfil")
        }
    }

    private var checkedItems: Set<String> { Set(checkedData.split(separator: "|").map(String.init)) }
    private func loadProfile() {
        if let data = profileData.data(using: .utf8), let saved = try? JSONDecoder().decode(NutritionProfile.self, from: data) {
            profile = saved
        }
        loaded = true
    }
    private func saveProfile() {
        guard profile.age >= 18, profile.height >= 120, profile.height <= 230, profile.weight >= 35, profile.weight <= 300 else { return }
        if let data = try? JSONEncoder().encode(profile), let value = String(data: data, encoding: .utf8) { profileData = value }
    }
    private func card<Content: View>(@ViewBuilder _ content: () -> Content) -> some View {
        VStack(alignment: .leading, spacing: 10, content: content).padding().frame(maxWidth: .infinity, alignment: .leading)
            .background(.white, in: RoundedRectangle(cornerRadius: 18))
    }
    private func macroCard(_ title: String, _ amount: Int, _ unit: String) -> some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(title).font(.caption).foregroundStyle(.secondary)
            Text("\(amount)\(unit)").font(.headline).foregroundStyle(green)
        }.frame(maxWidth: .infinity, alignment: .leading).padding(12).background(.white, in: RoundedRectangle(cornerRadius: 14))
    }
    private func mealRow(_ title: String, _ meal: String, _ calories: Double) -> some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(title).font(.caption).foregroundStyle(.secondary)
            Text(meal)
            Text("Objetivo orientativo: \(Int(calories.rounded())) kcal").font(.caption).foregroundStyle(green)
        }.padding(.vertical, 3)
    }
}
