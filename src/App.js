import React, { useState } from 'react';

const defaultFlow = [
  { id: 1, type: 'system', content: 'Hola, ¿en qué puedo ayudarte?' },
  { id: 2, type: 'user', content: '' }
];

export default function App() {
  const [flow, setFlow] = useState(defaultFlow);
  const [apiKey, setApiKey] = useState('');
  const [response, setResponse] = useState('');

  const handleRun = async () => {
    const userMsg = flow.find(f => f.type === 'user').content;
    const systemMsg = flow.find(f => f.type === 'system').content;

    const res = await fetch('https://api.openai.com/v1/chat/completions', {
      method: 'POST',
      headers: {
        'Authorization': 'Bearer ' + apiKey,
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        model: 'gpt-3.5-turbo',
        messages: [
          { role: 'system', content: systemMsg },
          { role: 'user', content: userMsg }
        ]
      })
    });

    const data = await res.json();
    const msg = data.choices?.[0]?.message?.content || 'Sin respuesta';
    setResponse(msg);
  };

  const handleChange = (id, value) => {
    setFlow(flow.map(f => (f.id === id ? { ...f, content: value } : f)));
  };

  return (
    <div className="p-6 font-sans max-w-2xl mx-auto">
      <h1 className="text-2xl font-bold mb-4">Synthflow Clone (MVP)</h1>
      <input
        className="border p-2 mb-4 w-full"
        type="text"
        placeholder="Tu OpenAI API Key"
        value={apiKey}
        onChange={e => setApiKey(e.target.value)}
      />
      {flow.map(block => (
        <div key={block.id} className="mb-3">
          <label className="block font-medium">{block.type === 'system' ? 'Mensaje del sistema' : 'Entrada del usuario'}</label>
          <textarea
            className="w-full border p-2"
            value={block.content}
            onChange={e => handleChange(block.id, e.target.value)}
          />
        </div>
      ))}
      <button
        onClick={handleRun}
        className="bg-blue-500 text-white px-4 py-2 rounded mt-2"
      >
        Ejecutar flujo
      </button>

      {response && (
        <div className="mt-4 p-3 border rounded bg-gray-100">
          <strong>Respuesta de GPT:</strong>
          <p>{response}</p>
        </div>
      )}
    </div>
  );
}
