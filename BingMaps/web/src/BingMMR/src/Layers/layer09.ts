export interface Layer09Options { visible: boolean; opacity: number; }
export class Layer09 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer09Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
