// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCHorseRefineInfoPacket : IMessage<GCHorseRefineInfoPacket>
    {
        private static readonly MessageParser<GCHorseRefineInfoPacket> _parser = new MessageParser<GCHorseRefineInfoPacket>(() => new GCHorseRefineInfoPacket());
        
        public static MessageParser<GCHorseRefineInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCHorseRefineInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint refine_index_;
        public uint RefineIndex
        {
            get { return refine_index_; }
            set { refine_index_ = value; }
        }

        private uint current_level_;
        public uint CurrentLevel
        {
            get { return current_level_; }
            set { current_level_ = value; }
        }

        private TRefineTable refine_;
        public TRefineTable Refine
        {
            get { return refine_; }
            set { refine_ = value; }
        }

        public GCHorseRefineInfoPacket Clone() { return new GCHorseRefineInfoPacket(this); }

        public GCHorseRefineInfoPacket(GCHorseRefineInfoPacket other) : this()
        {
            refine_index_ = other.refine_index_;
            current_level_ = other.current_level_;
            refine_ = other.refine_;
        }

        public override bool Equals(object other) { return Equals(other as GCHorseRefineInfoPacket); }
        
        public bool Equals(GCHorseRefineInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCHorseRefineInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
