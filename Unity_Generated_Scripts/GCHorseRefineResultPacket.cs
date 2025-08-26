// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCHorseRefineResultPacket : IMessage<GCHorseRefineResultPacket>
    {
        private static readonly MessageParser<GCHorseRefineResultPacket> _parser = new MessageParser<GCHorseRefineResultPacket>(() => new GCHorseRefineResultPacket());
        
        public static MessageParser<GCHorseRefineResultPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCHorseRefineResultPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool success_;
        public bool Success
        {
            get { return success_; }
            set { success_ = value; }
        }

        public GCHorseRefineResultPacket Clone() { return new GCHorseRefineResultPacket(this); }

        public GCHorseRefineResultPacket(GCHorseRefineResultPacket other) : this()
        {
            success_ = other.success_;
        }

        public override bool Equals(object other) { return Equals(other as GCHorseRefineResultPacket); }
        
        public bool Equals(GCHorseRefineResultPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCHorseRefineResultPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
