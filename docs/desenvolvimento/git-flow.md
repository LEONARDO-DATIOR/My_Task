## Fluxo de Trabalho

```text
main
 └── develop
      ├── feature/*
      ├── bugfix/*
      ├── release/*
      └── hotfix/*
```

1. Criar uma branch a partir da `develop`.
2. Implementar a alteração.
3. Realizar commits seguindo o padrão definido.
4. Abrir Pull Request.
5. Realizar Code Review.
6. Efetuar merge para `develop`.
7. Publicar em `main` através de uma release.

---

# 📝 Padrão de Commits

O projeto adota o padrão **Conventional Commits + Emojis**.

## Estrutura

```text
<emoji> <tipo>(<escopo>): <descrição>
```

## Tipos de Commits

```text
✨ feat(escopo): adiciona uma nova funcionalidade
🐛 fix(escopo): corrige um bug existente
📝 docs(escopo): cria ou atualiza documentação
💄 style(escopo): ajustes de formatação e estilo
♻️ refactor(escopo): refatora código sem alterar comportamento
✅ test(escopo): adiciona ou modifica testes
📦 build(escopo): altera build ou dependências
🔧 chore(escopo): tarefas administrativas e configurações
```

## Exemplos

```text
✨ feat(auth): adiciona autenticação com Microsoft Entra ID
🐛 fix(login): corrige erro na validação de credenciais
📝 docs(readme): atualiza guia de instalação
💄 style(frontend): padroniza formatação dos componentes
♻️ refactor(api): simplifica regras de negócio
✅ test(auth): adiciona testes para login
📦 build(deps): atualiza dependências do projeto
🔧 chore(ci): ajusta pipeline de integração contínua
```

---

# ✅ Boas Práticas

- Utilizar Pull Requests para toda alteração.
- Manter commits pequenos e objetivos.
- Garantir revisão de código antes do merge.
- Atualizar documentação sempre que necessário.
- Criar testes para novas funcionalidades.

---

# 👥 Contribuição

1. Crie uma branch a partir da `develop`.
2. Realize as alterações necessárias.
3. Utilize o padrão de commits definido.
4. Abra um Pull Request.
5. Aguarde aprovação para merge.

---
