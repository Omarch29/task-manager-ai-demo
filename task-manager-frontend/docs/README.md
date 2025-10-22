# Task Manager Frontend Documentation

This directory contains the Docusaurus documentation site for the Task Manager Frontend components, hooks, and services.

## Getting Started

### Prerequisites

- Node.js 18 or higher
- npm or yarn package manager

### Installation

The documentation dependencies are already installed as part of the main frontend project.

### Running the Documentation Site

From the frontend project root directory:

```bash
# Start the documentation development server
npm run docs:start

# Build the documentation for production
npm run docs:build

# Serve the built documentation
npm run docs:serve
```

Or from this docs directory:

```bash
# Start the development server
npx docusaurus start

# Build for production
npx docusaurus build

# Serve the built site
npx docusaurus serve
```

### Accessing the Documentation

Once started, the documentation will be available at:
- Development server: http://localhost:3000
- Custom port: http://localhost:3001 (if specified)

## Documentation Structure

```
docs/
├── docs/                    # Documentation content
│   ├── intro.md            # Introduction page
│   ├── components/         # Component documentation
│   │   ├── task-form.md
│   │   ├── task-list.md
│   │   └── task-summary.md
│   ├── hooks/              # Custom hooks documentation
│   │   └── use-signalr.md
│   ├── services/           # Service documentation
│   │   └── api.md
│   └── types/              # TypeScript interfaces
│       └── interfaces.md
├── src/                    # Custom components and CSS
├── static/                 # Static assets
├── docusaurus.config.js    # Docusaurus configuration
└── sidebars.js            # Sidebar navigation
```

## Features

- **Component Documentation**: Detailed documentation for all React components
- **Hook Documentation**: Custom hooks with usage examples
- **API Documentation**: Service layer and API integration guides
- **Type Documentation**: TypeScript interfaces and type definitions
- **Interactive Examples**: Code examples with syntax highlighting
- **Responsive Design**: Works on desktop and mobile devices
- **Search**: Built-in search functionality
- **Dark Mode**: Toggle between light and dark themes

## Adding New Documentation

### Adding a New Page

1. Create a new markdown file in the appropriate directory under `docs/`
2. Add the page to `sidebars.js` if needed
3. Use proper frontmatter for metadata

### Adding a New Section

1. Create a new directory under `docs/`
2. Add markdown files for the section
3. Update `sidebars.js` to include the new section

### Markdown Features

The documentation supports:
- Standard Markdown syntax
- Code blocks with syntax highlighting
- Admonitions (notes, warnings, tips)
- Tabs and other Docusaurus components
- MDX for interactive content

## Configuration

The main configuration is in `docusaurus.config.js`. Key settings include:

- Site metadata (title, description, URL)
- Theme configuration
- Plugin settings
- Navigation structure

## Deployment

The documentation can be deployed to various platforms:

- GitHub Pages
- Netlify
- Vercel
- Any static hosting service

Build the site with `npm run docs:build` and deploy the `build/` directory.

## Troubleshooting

### Common Issues

1. **Port already in use**: Change the port with `--port` flag
2. **Build errors**: Check for broken links or invalid markdown
3. **Missing dependencies**: Run `npm install` in the project root

### Getting Help

- Check the [Docusaurus documentation](https://docusaurus.io/)
- Review the configuration files
- Check the console for error messages