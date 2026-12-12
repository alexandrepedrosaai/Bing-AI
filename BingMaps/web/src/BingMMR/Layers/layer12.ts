export interface Layer12Options { visible: boolean; opacity: number; }
export class Layer12 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer12Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
