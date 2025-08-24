// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSpecificEffectPacket : IMessage<GCSpecificEffectPacket>
    {
        private static readonly MessageParser<GCSpecificEffectPacket> _parser = new MessageParser<GCSpecificEffectPacket>(() => new GCSpecificEffectPacket());
        
        public static MessageParser<GCSpecificEffectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSpecificEffectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private Google.Protobuf.ByteString effect_file_;
        public Google.Protobuf.ByteString EffectFile
        {
            get { return effect_file_; }
            set { effect_file_ = value; }
        }

        public GCSpecificEffectPacket Clone() { return new GCSpecificEffectPacket(this); }

        public GCSpecificEffectPacket(GCSpecificEffectPacket other) : this()
        {
            vid_ = other.vid_;
            effect_file_ = other.effect_file_;
        }

        public override bool Equals(object other) { return Equals(other as GCSpecificEffectPacket); }
        
        public bool Equals(GCSpecificEffectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSpecificEffectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
